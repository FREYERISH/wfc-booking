// Controllers/BookingController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WFC.API.Models.DTOs;
using WFC.API.Services.Interfaces;

namespace WFC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingService bookingService, ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        /// <summary>
        /// Create new booking (Public)
        /// Step 1: User fills form and creates booking
        /// Returns Razorpay order details for payment
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDTO createBookingDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creating booking for {Email} for match {MatchId}",
                createBookingDto.Email, createBookingDto.MatchId);

            var result = await _bookingService.CreateBookingAsync(createBookingDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Confirm booking after payment (Public)
        /// Step 2: After Razorpay payment, verify and confirm booking
        /// </summary>
        [HttpPost("{bookingId}/confirm")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmBooking(int bookingId, [FromBody] VerifyPaymentDTO verifyPaymentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Confirming booking {BookingId} with payment {PaymentId}",
                bookingId, verifyPaymentDto.RazorpayPaymentId);

            var result = await _bookingService.ConfirmBookingAsync(bookingId, verifyPaymentDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get booking by ID (Public)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var result = await _bookingService.GetBookingByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all bookings for a match (Admin only)
        /// </summary>
        [HttpGet("match/{matchId}")]
        [Authorize]
        public async Task<IActionResult> GetBookingsByMatchId(int matchId)
        {
            var result = await _bookingService.GetBookingsByMatchIdAsync(matchId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get my bookings by email (Public)
        /// User can see their booking history
        /// </summary>
        [HttpGet("my-bookings")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMyBookings([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email is required");
            }

            var result = await _bookingService.GetMyBookingsAsync(email);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Cancel booking and process refund (Public)
        /// </summary>
        [HttpPost("cancel")]
        [AllowAnonymous]
        public async Task<IActionResult> CancelBooking([FromBody] CancelBookingDTO cancelBookingDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Cancelling booking {BookingId}", cancelBookingDto.BookingId);

            var result = await _bookingService.CancelBookingAsync(cancelBookingDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Process expired bookings (Admin/Background Service)
        /// This can be called manually or by background service
        /// </summary>
        [HttpPost("process-expired")]
        [Authorize]
        public async Task<IActionResult> ProcessExpiredBookings()
        {
            _logger.LogInformation("Processing expired bookings");

            var result = await _bookingService.ProcessExpiredBookingsAsync();

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                status = "healthy",
                timestamp = DateTime.Now,
                service = "BookingController"
            });
        }
    }
}