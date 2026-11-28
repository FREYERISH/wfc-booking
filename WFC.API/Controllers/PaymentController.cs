// Controllers/PaymentController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WFC.API.Models.DTOs;
using WFC.API.Services.Interfaces;

namespace WFC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        /// <summary>
        /// Create Razorpay payment order (Internal use)
        /// This is usually called by BookingService
        /// </summary>
        [HttpPost("create-order/{bookingId}")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateOrder(int bookingId)
        {
            _logger.LogInformation("Creating payment order for booking {BookingId}", bookingId);

            var result = await _paymentService.CreateOrderAsync(bookingId);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Verify Razorpay payment signature (Public)
        /// Called after user completes payment on Razorpay
        /// </summary>
        [HttpPost("verify")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyPayment([FromBody] VerifyPaymentDTO verifyPaymentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Verifying payment for order {OrderId}",
                verifyPaymentDto.RazorpayOrderId);

            var result = await _paymentService.VerifyPaymentAsync(verifyPaymentDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get payment details by order ID (Public)
        /// </summary>
        [HttpGet("order/{orderId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaymentByOrderId(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return BadRequest("Order ID is required");
            }

            var result = await _paymentService.GetPaymentByOrderIdAsync(orderId);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Process refund for a booking (Admin)
        /// Used when cancelling bookings
        /// </summary>
        [HttpPost("refund/{bookingId}")]
        [Authorize]
        public async Task<IActionResult> ProcessRefund(int bookingId, [FromBody] RefundRequestDTO refundDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Processing refund for booking {BookingId}", bookingId);

            var result = await _paymentService.ProcessRefundAsync(bookingId, refundDto.Reason);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Razorpay webhook endpoint (for production use)
        /// Razorpay will call this endpoint for payment status updates
        /// </summary>
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> RazorpayWebhook([FromBody] object webhookData)
        {
            try
            {
                _logger.LogInformation("Received Razorpay webhook: {Data}", webhookData);

                // TODO: Verify webhook signature
                // TODO: Process webhook event based on event type
                // Common events: payment.authorized, payment.captured, payment.failed, refund.processed

                return Ok(new { status = "webhook received" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Razorpay webhook");
                return StatusCode(500, "Error processing webhook");
            }
        }
    }

    // DTO for refund request
    public class RefundRequestDTO
    {
        public string Reason { get; set; }
    }
}