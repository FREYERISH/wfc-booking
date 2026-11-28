// Controllers/PaymentController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using WFC.API.Models.DTOs;
using WFC.API.Services.Interfaces;

namespace WFC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPaymentService paymentService,
            IConfiguration configuration,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _configuration = configuration;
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
        public async Task<IActionResult> RazorpayWebhook()
        {
            try
            {
                // Read the raw request body. The signature is computed over the exact bytes
                // Razorpay sent, so we must NOT let model binding re-serialize it.
                string payload;
                using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    payload = await reader.ReadToEndAsync();
                }

                var webhookSecret = _configuration["Razorpay:WebhookSecret"];
                if (string.IsNullOrEmpty(webhookSecret))
                {
                    // Fail closed: if no secret is configured we cannot trust the caller.
                    _logger.LogError("Razorpay webhook secret is not configured; rejecting webhook");
                    return StatusCode(500, new { status = "webhook not configured" });
                }

                // Razorpay sends the signature in this header: HMAC-SHA256(body, webhookSecret).
                var receivedSignature = Request.Headers["X-Razorpay-Signature"].ToString();
                var expectedSignature = ComputeHmacSha256(payload, webhookSecret);

                // Fixed-time comparison so an attacker can't guess the signature byte-by-byte
                // by measuring how long the comparison takes (timing attack).
                var isValid = !string.IsNullOrEmpty(receivedSignature) &&
                    CryptographicOperations.FixedTimeEquals(
                        Encoding.UTF8.GetBytes(receivedSignature),
                        Encoding.UTF8.GetBytes(expectedSignature));

                if (!isValid)
                {
                    _logger.LogWarning("Razorpay webhook rejected: invalid signature");
                    return Unauthorized(new { status = "invalid signature" });
                }

                _logger.LogInformation("Verified Razorpay webhook received");

                // TODO: Process the verified event by type (payment.captured, refund.processed, ...)

                return Ok(new { status = "webhook received" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Razorpay webhook");
                return StatusCode(500, "Error processing webhook");
            }
        }

        private static string ComputeHmacSha256(string payload, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }

    // DTO for refund request
    public class RefundRequestDTO
    {
        public string Reason { get; set; }
    }
}