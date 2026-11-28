using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;
using WFC.API.Models.DTOs;
using WFC.API.Models.Entities;
using WFC.API.Models.Responses;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Services.Implementations
{
    public class RazorpayService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<RazorpayService> _logger;
        private readonly string _keyId;
        private readonly string _keySecret;

        public RazorpayService(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository,
            IConfiguration configuration,
            ILogger<RazorpayService> logger)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _configuration = configuration;
            _logger = logger;
            _keyId = _configuration["Razorpay:KeyId"];
            _keySecret = _configuration["Razorpay:KeySecret"];
        }

        public async Task<ApiResponse<BookingResponse>> CreateOrderAsync(int bookingId)
        {
            try
            {
                var booking = await _bookingRepository.GetByIdAsync(bookingId);
                if (booking == null)
                {
                    return ApiResponse<BookingResponse>.ErrorResponse("Booking not found");
                }

                // Initialize Razorpay client
                RazorpayClient client = new RazorpayClient(_keyId, _keySecret);

                // Create order options
                Dictionary<string, object> options = new Dictionary<string, object>
                {
                    { "amount", (int)(booking.TotalAmount * 100) }, // Amount in paise
                    { "currency", "INR" },
                    { "receipt", $"BOOKING_{booking.BookingId}" },
                    { "notes", new Dictionary<string, string>
                        {
                            { "booking_id", booking.BookingId.ToString() },
                            { "player_name", booking.PlayerName },
                            { "match_id", booking.MatchId.ToString() }
                        }
                    }
                };

                // Create Razorpay order
                Order order = client.Order.Create(options);
                string orderId = order["id"].ToString();

                // Save payment record
                var payment = new Models.Entities.Payment
                {
                    BookingId = booking.BookingId,
                    RazorpayOrderId = orderId,
                    Amount = booking.TotalAmount,
                    Currency = "INR",
                    PaymentStatus = Constants.RazorpayStatusCreated
                };

                await _paymentRepository.CreateAsync(payment);

                // Update booking with order ID
                booking.RazorpayOrderId = orderId;
                await _bookingRepository.UpdateAsync(booking);

                var response = new BookingResponse
                {
                    BookingId = booking.BookingId,
                    RazorpayOrderId = orderId,
                    RazorpayKey = _keyId,
                    Amount = booking.TotalAmount,
                    Currency = "INR",
                    PlayerName = booking.PlayerName,
                    Email = booking.Email,
                    MobileNumber = booking.MobileNumber
                };

                return ApiResponse<BookingResponse>.SuccessResponse(response, "Payment order created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Razorpay order for booking: {BookingId}", bookingId);
                return ApiResponse<BookingResponse>.ErrorResponse(
                    "Error creating payment order",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<PaymentResponse>> VerifyPaymentAsync(VerifyPaymentDTO verifyPaymentDto)
        {
            try
            {
                // Get payment record
                var payment = await _paymentRepository.GetByOrderIdAsync(verifyPaymentDto.RazorpayOrderId);
                if (payment == null)
                {
                    return ApiResponse<PaymentResponse>.ErrorResponse("Payment record not found");
                }

                // Verify signature
                bool isValidSignature = VerifyRazorpaySignature(
                    verifyPaymentDto.RazorpayOrderId,
                    verifyPaymentDto.RazorpayPaymentId,
                    verifyPaymentDto.RazorpaySignature);

                if (!isValidSignature)
                {
                    payment.PaymentStatus = Constants.RazorpayStatusFailed;
                    await _paymentRepository.UpdateAsync(payment);

                    return ApiResponse<PaymentResponse>.ErrorResponse("Invalid payment signature");
                }

                // Update payment record
                payment.RazorpayPaymentId = verifyPaymentDto.RazorpayPaymentId;
                payment.RazorpaySignature = verifyPaymentDto.RazorpaySignature;
                payment.PaymentStatus = Constants.RazorpayStatusCaptured;

                await _paymentRepository.UpdateAsync(payment);

                var response = new PaymentResponse
                {
                    IsSuccess = true,
                    Message = "Payment verified successfully",
                    BookingId = payment.BookingId,
                    TransactionId = verifyPaymentDto.RazorpayPaymentId
                };

                return ApiResponse<PaymentResponse>.SuccessResponse(response, "Payment verified successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying payment");
                return ApiResponse<PaymentResponse>.ErrorResponse(
                    "Error verifying payment",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> ProcessRefundAsync(int bookingId, string reason)
        {
            try
            {
                var payment = await _paymentRepository.GetByBookingIdAsync(bookingId);
                if (payment == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Payment record not found");
                }

                if (payment.PaymentStatus != Constants.RazorpayStatusCaptured)
                {
                    return ApiResponse<bool>.ErrorResponse("Payment is not captured, cannot refund");
                }

                // Initialize Razorpay client
                RazorpayClient client = new RazorpayClient(_keyId, _keySecret);

                // Create refund
                Dictionary<string, object> refundRequest = new Dictionary<string, object>
                {
                    { "amount", (int)(payment.Amount * 100) }, // Amount in paise
                    { "speed", "normal" },
                    { "notes", new Dictionary<string, string>
                        {
                            { "reason", reason },
                            { "booking_id", bookingId.ToString() }
                        }
                    }
                };

                Refund refund = client.Payment.Fetch(payment.RazorpayPaymentId).Refund(refundRequest);
                string refundId = refund["id"].ToString();

                // Update payment record
                payment.RefundId = refundId;
                payment.RefundAmount = payment.Amount;
                payment.RefundStatus = "Processed";
                payment.PaymentStatus = Constants.RazorpayStatusRefunded;

                await _paymentRepository.UpdateAsync(payment);

                return ApiResponse<bool>.SuccessResponse(true, "Refund initiated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing refund for booking: {BookingId}", bookingId);
                return ApiResponse<bool>.ErrorResponse(
                    "Error processing refund",
                    new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<PaymentDTO>> GetPaymentByOrderIdAsync(string orderId)
        {
            try
            {
                var payment = await _paymentRepository.GetByOrderIdAsync(orderId);
                if (payment == null)
                {
                    return ApiResponse<PaymentDTO>.ErrorResponse("Payment not found");
                }

                var paymentDto = new PaymentDTO
                {
                    PaymentId = payment.PaymentId,
                    BookingId = payment.BookingId,
                    RazorpayOrderId = payment.RazorpayOrderId,
                    RazorpayPaymentId = payment.RazorpayPaymentId,
                    Amount = payment.Amount,
                    PaymentStatus = payment.PaymentStatus,
                    CreatedAt = payment.CreatedAt
                };

                return ApiResponse<PaymentDTO>.SuccessResponse(paymentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment by order ID: {OrderId}", orderId);
                return ApiResponse<PaymentDTO>.ErrorResponse(
                    "Error retrieving payment",
                    new List<string> { ex.Message });
            }
        }

        private bool VerifyRazorpaySignature(string orderId, string paymentId, string signature)
        {
            try
            {
                string payload = $"{orderId}|{paymentId}";

                using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_keySecret)))
                {
                    var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                    var computedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

                    return computedSignature == signature;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying Razorpay signature");
                return false;
            }
        }
    }
}