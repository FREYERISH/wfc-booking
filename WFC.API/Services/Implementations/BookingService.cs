// Services/Implementations/BookingService.cs
using WFC.API.Models.DTOs;
using WFC.API.Models.Entities;
using WFC.API.Models.Responses;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IWaitingListRepository _waitingListRepository;
        private readonly IPaymentService _paymentService;
        private readonly IEmailService _emailService;
        private readonly IWhatsAppService _whatsAppService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingService> _logger;

        public BookingService(
            IBookingRepository bookingRepository,
            IMatchRepository matchRepository,
            IWaitingListRepository waitingListRepository,
            IPaymentService paymentService,
            IEmailService emailService,
            IWhatsAppService whatsAppService,
            IConfiguration configuration,
            ILogger<BookingService> logger)
        {
            _bookingRepository = bookingRepository;
            _matchRepository = matchRepository;
            _waitingListRepository = waitingListRepository;
            _paymentService = paymentService;
            _emailService = emailService;
            _whatsAppService = whatsAppService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ApiResponse<BookingResponse>> CreateBookingAsync(CreateBookingDTO createBookingDto)
        {
            try
            {
                // Get match details
                var match = await _matchRepository.GetByIdAsync(createBookingDto.MatchId);
                if (match == null)
                {
                    return ApiResponse<BookingResponse>.ErrorResponse("Match not found");
                }

                // Validate match
                if (!match.IsActive)
                {
                    return ApiResponse<BookingResponse>.ErrorResponse("Match is not active");
                }

                if (match.MatchDate < DateTime.Now)
                {
                    return ApiResponse<BookingResponse>.ErrorResponse("Cannot book for past matches");
                }

                // Check if user already has a booking for this match
                var existingBooking = await _bookingRepository.BookingExistsForMatchAsync(
                    createBookingDto.MatchId,
                    createBookingDto.Email);

                if (existingBooking)
                {
                    return ApiResponse<BookingResponse>.ErrorResponse("You already have a booking for this match");
                }

                // Check available slots
                if (match.AvailableSlots < createBookingDto.NumberOfPlayers)
                {
                    // Add to waiting list
                    var position = await _waitingListRepository.GetNextPositionAsync(createBookingDto.MatchId);
                    var waitingList = new WaitingList
                    {
                        MatchId = createBookingDto.MatchId,
                        PlayerName = createBookingDto.PlayerName,
                        MobileNumber = createBookingDto.MobileNumber,
                        Email = createBookingDto.Email,
                        NumberOfPlayers = createBookingDto.NumberOfPlayers,
                        Position = position,
                        Status = Constants.WaitingListStatusActive
                    };

                    await _waitingListRepository.CreateAsync(waitingList);
                    return ApiResponse<BookingResponse>.ErrorResponse(
                        $"No slots available. You have been added to the waiting list at position {position}");
                }

                // Calculate amount
                var totalAmount = match.PricePerSlot * createBookingDto.NumberOfPlayers;

                // Create booking with temporary hold
                // Fall back to 10 minutes if the setting is missing, so a bad config can't create a 0-minute hold
                var holdMinutes = _configuration.GetValue<int?>("BookingSettings:TemporaryHoldMinutes") ?? 10;
                var booking = new Booking
                {
                    MatchId = createBookingDto.MatchId,
                    PlayerName = createBookingDto.PlayerName,
                    MobileNumber = createBookingDto.MobileNumber,
                    Email = createBookingDto.Email,
                    NumberOfPlayers = createBookingDto.NumberOfPlayers,
                    TotalAmount = totalAmount,
                    BookingStatus = Constants.BookingStatusPending,
                    PaymentStatus = Constants.PaymentStatusPending,
                    ExpiryTime = DateTime.Now.AddMinutes(holdMinutes)
                };

                var createdBooking = await _bookingRepository.CreateAsync(booking);

                // Temporarily hold slots atomically
                var slotsReserved = await _matchRepository.UpdateAvailableSlotsAsync(
                    createBookingDto.MatchId,
                    createBookingDto.NumberOfPlayers);

                if (!slotsReserved)
                {
                    await _bookingRepository.DeleteAsync(createdBooking.BookingId);

                    return ApiResponse<BookingResponse>.ErrorResponse(
                        "Sorry, these slots are no longer available. Please try again.");
                }

                // Create Razorpay order
                var orderResponse = await _paymentService.CreateOrderAsync(createdBooking.BookingId);

                if (!orderResponse.Success)
                {
                    // Rollback
                    await _matchRepository.RestoreSlotsAsync(
                        createBookingDto.MatchId,
                        createBookingDto.NumberOfPlayers);
                    await _bookingRepository.DeleteAsync(createdBooking.BookingId);

                    return ApiResponse<BookingResponse>.ErrorResponse(
                        "Failed to create payment order",
                        orderResponse.Errors);
                }

                return ApiResponse<BookingResponse>.SuccessResponse(
                    orderResponse.Data,
                    $"Booking created. Please complete payment within {holdMinutes} minutes");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                return ApiResponse<BookingResponse>.ErrorResponse(
                    "Error creating booking",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<BookingDTO>> GetBookingByIdAsync(int bookingId)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(bookingId);
                if (booking == null)
                {
                    return ApiResponse<BookingDTO>.ErrorResponse("Booking not found");
                }

                var bookingDto = MapToBookingDTO(booking);
                return ApiResponse<BookingDTO>.SuccessResponse(bookingDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting booking: {BookingId}", bookingId);
                return ApiResponse<BookingDTO>.ErrorResponse(
                    "Error retrieving booking",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<IEnumerable<BookingDTO>>> GetBookingsByMatchIdAsync(int matchId)
        {
            try
            {
                var bookings = await _bookingRepository.GetByMatchIdAsync(matchId);
                var bookingDtos = bookings.Select(MapToBookingDTO).ToList();
                return ApiResponse<IEnumerable<BookingDTO>>.SuccessResponse(bookingDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting bookings for match: {MatchId}", matchId);
                return ApiResponse<IEnumerable<BookingDTO>>.ErrorResponse(
                    "Error retrieving bookings",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<IEnumerable<BookingDTO>>> GetMyBookingsAsync(string email)
        {
            try
            {
                var bookings = await _bookingRepository.GetByEmailAsync(email);
                var bookingDtos = bookings.Select(MapToBookingDTO).ToList();
                return ApiResponse<IEnumerable<BookingDTO>>.SuccessResponse(bookingDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting bookings for email: {Email}", email);
                return ApiResponse<IEnumerable<BookingDTO>>.ErrorResponse(
                    "Error retrieving bookings",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<PaymentResponse>> ConfirmBookingAsync(
            int bookingId,
            VerifyPaymentDTO verifyPaymentDto)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(bookingId);
                if (booking == null)
                {
                    return ApiResponse<PaymentResponse>.ErrorResponse("Booking not found");
                }

                // Check 1: the payment must belong to THIS booking.
                // The Razorpay signature only proves "order X was paid", not which booking order X is for.
                // Without this check, one real payment could be replayed to confirm a different booking.
                if (string.IsNullOrEmpty(booking.RazorpayOrderId) ||
                    booking.RazorpayOrderId != verifyPaymentDto.RazorpayOrderId)
                {
                    _logger.LogWarning(
                        "Order {OrderId} does not belong to booking {BookingId}",
                        verifyPaymentDto.RazorpayOrderId, bookingId);
                    return ApiResponse<PaymentResponse>.ErrorResponse("Payment does not belong to this booking");
                }

                // Check 2: idempotency. A double-click or retry must not confirm twice or resend emails.
                if (booking.BookingStatus == Constants.BookingStatusConfirmed)
                {
                    return ApiResponse<PaymentResponse>.ErrorResponse("Booking is already confirmed");
                }

                // Verify payment signature with Razorpay
                var paymentVerification = await _paymentService.VerifyPaymentAsync(verifyPaymentDto);

                if (!paymentVerification.Success || !paymentVerification.Data.IsSuccess)
                {
                    booking.PaymentStatus = Constants.PaymentStatusFailed;
                    await _bookingRepository.UpdateAsync(booking);

                    return ApiResponse<PaymentResponse>.ErrorResponse(
                        "Payment verification failed",
                        paymentVerification.Errors);
                }

                // Check 3: the user paid, but the hold may have expired first. If so, the expiry job
                // already gave the slots back. Confirming blindly here would overbook the match.
                // Try to reserve the slots again; if someone else took them, refund automatically.
                if (booking.BookingStatus == Constants.BookingStatusCancelled)
                {
                    var reReserved = await _matchRepository.UpdateAvailableSlotsAsync(
                        booking.MatchId,
                        booking.NumberOfPlayers);

                    if (!reReserved)
                    {
                        var refund = await _paymentService.ProcessRefundAsync(
                            booking.BookingId,
                            "Payment received after hold expired; slots no longer available");

                        if (refund.Success)
                        {
                            booking.PaymentStatus = Constants.PaymentStatusRefunded;
                        }
                        else
                        {
                            _logger.LogError(
                                "Auto-refund failed for late payment on booking {BookingId}. Manual refund needed.",
                                booking.BookingId);
                        }
                        await _bookingRepository.UpdateAsync(booking);

                        return ApiResponse<PaymentResponse>.ErrorResponse(
                            "Your payment window expired and the slots were taken. A full refund has been initiated.");
                    }

                    // Slots re-reserved: undo the expiry cancellation
                    booking.CancellationDate = null;
                    booking.CancellationReason = null;
                }

                // Update booking status
                booking.BookingStatus = Constants.BookingStatusConfirmed;
                booking.PaymentStatus = Constants.PaymentStatusCompleted;
                booking.RazorpayPaymentId = verifyPaymentDto.RazorpayPaymentId;
                booking.RazorpaySignature = verifyPaymentDto.RazorpaySignature;
                booking.ExpiryTime = null;

                await _bookingRepository.UpdateAsync(booking);

                // Send confirmation email
                var matchDetails = $"{booking.Match.Location} - {booking.Match.MatchDate:dd MMM yyyy, hh:mm tt}";
                await _emailService.SendBookingConfirmationEmailAsync(
                    booking.Email,
                    booking.PlayerName,
                    matchDetails,
                    booking.BookingId.ToString(),
                    booking.TotalAmount);

                // Send payment receipt
                await _emailService.SendPaymentReceiptAsync(
                    booking.Email,
                    booking.PlayerName,
                    matchDetails,
                    verifyPaymentDto.RazorpayPaymentId,
                    booking.TotalAmount);

                // Get updated player list and send WhatsApp notification to admin
                var playerNames = await _matchRepository.GetBookedPlayerNamesAsync(booking.MatchId);
                var match = await _matchRepository.GetByIdAsync(booking.MatchId);

                await _whatsAppService.SendBookingNotificationToAdminAsync(
                    booking.PlayerName,
                    matchDetails,
                    playerNames.Count,
                    match.AvailableSlots);

                return ApiResponse<PaymentResponse>.SuccessResponse(
                    paymentVerification.Data,
                    "Booking confirmed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming booking: {BookingId}", bookingId);
                return ApiResponse<PaymentResponse>.ErrorResponse(
                    "Error confirming booking",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> CancelBookingAsync(CancelBookingDTO cancelBookingDto)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(cancelBookingDto.BookingId);

                // Ownership check. Booking IDs are sequential (1, 2, 3...), so they're easy to guess.
                // Return the same "not found" message whether the ID is wrong or the email is wrong,
                // so an attacker can't use this endpoint to learn which booking IDs exist.
                if (booking == null ||
                    string.IsNullOrWhiteSpace(cancelBookingDto.Email) ||
                    !string.Equals(booking.Email?.Trim(), cancelBookingDto.Email.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return ApiResponse<bool>.ErrorResponse("Booking not found");
                }

                if (booking.BookingStatus == Constants.BookingStatusCancelled)
                {
                    return ApiResponse<bool>.ErrorResponse("Booking is already cancelled");
                }

                if (booking.BookingStatus != Constants.BookingStatusConfirmed)
                {
                    return ApiResponse<bool>.ErrorResponse("Only confirmed bookings can be cancelled");
                }

                // Process refund
                var refundResponse = await _paymentService.ProcessRefundAsync(
                    booking.BookingId,
                    cancelBookingDto.CancellationReason);

                if (!refundResponse.Success)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Failed to process refund",
                        refundResponse.Errors);
                }

                // Update booking status
                booking.BookingStatus = Constants.BookingStatusCancelled;
                booking.PaymentStatus = Constants.PaymentStatusRefunded;
                booking.CancellationDate = DateTime.Now;
                booking.CancellationReason = cancelBookingDto.CancellationReason;

                await _bookingRepository.UpdateAsync(booking);

                // Restore slots
                await _matchRepository.RestoreSlotsAsync(booking.MatchId, booking.NumberOfPlayers);

                // Send cancellation email
                var matchDetails = $"{booking.Match.Location} - {booking.Match.MatchDate:dd MMM yyyy, hh:mm tt}";
                await _emailService.SendBookingCancellationEmailAsync(
                    booking.Email,
                    booking.PlayerName,
                    matchDetails,
                    booking.TotalAmount);

                // Check waiting list and notify next person
                var nextInQueue = await _waitingListRepository.GetNextInQueueAsync(booking.MatchId);
                if (nextInQueue != null)
                {
                    var expiryMinutes = _configuration.GetValue<int>("BookingSettings:WaitingListNotificationExpiryMinutes");
                    nextInQueue.Status = Constants.WaitingListStatusNotified;
                    nextInQueue.NotifiedAt = DateTime.Now;
                    nextInQueue.ExpiryTime = DateTime.Now.AddMinutes(expiryMinutes);

                    await _waitingListRepository.UpdateAsync(nextInQueue);

                    await _emailService.SendWaitingListNotificationAsync(
                        nextInQueue.Email,
                        nextInQueue.PlayerName,
                        matchDetails);
                }

                // Notify admin
                var match = await _matchRepository.GetByIdAsync(booking.MatchId);
                await _whatsAppService.SendCancellationNotificationToAdminAsync(
                    booking.PlayerName,
                    matchDetails,
                    match.AvailableSlots);

                return ApiResponse<bool>.SuccessResponse(true, "Booking cancelled and refund initiated");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling booking: {BookingId}", cancelBookingDto.BookingId);
                return ApiResponse<bool>.ErrorResponse(
                    "Error cancelling booking",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> ProcessExpiredBookingsAsync()
        {
            try
            {
                var expiredBookings = await _bookingRepository.GetExpiredPendingBookingsAsync();

                foreach (var booking in expiredBookings)
                {
                    // Restore slots
                    await _matchRepository.RestoreSlotsAsync(booking.MatchId, booking.NumberOfPlayers);

                    // Update booking status
                    booking.BookingStatus = Constants.BookingStatusCancelled;
                    booking.PaymentStatus = Constants.PaymentStatusFailed;
                    booking.CancellationDate = DateTime.Now;
                    booking.CancellationReason = "Payment not completed within time limit";

                    await _bookingRepository.UpdateAsync(booking);

                    _logger.LogInformation("Expired booking {BookingId} processed", booking.BookingId);
                }

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    $"Processed {expiredBookings.Count()} expired bookings");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing expired bookings");
                return ApiResponse<bool>.ErrorResponse(
                    "Error processing expired bookings",
                    new List<string> { ex.Message });
            }
        }

        private BookingDTO MapToBookingDTO(Booking booking)
        {
            return new BookingDTO
            {
                BookingId = booking.BookingId,
                MatchId = booking.MatchId,
                PlayerName = booking.PlayerName,
                MobileNumber = booking.MobileNumber,
                Email = booking.Email,
                NumberOfPlayers = booking.NumberOfPlayers,
                TotalAmount = booking.TotalAmount,
                BookingStatus = booking.BookingStatus,
                PaymentStatus = booking.PaymentStatus,
                BookingDate = booking.BookingDate,
                Match = booking.Match != null ? new MatchDTO
                {
                    MatchId = booking.Match.MatchId,
                    MatchDate = booking.Match.MatchDate,
                    Location = booking.Match.Location,
                    PricePerSlot = booking.Match.PricePerSlot
                } : null
            };
        }
    }
}