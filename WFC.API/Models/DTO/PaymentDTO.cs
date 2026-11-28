using System.ComponentModel.DataAnnotations;

namespace WFC.API.Models.DTOs
{
    public class PaymentDTO
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public string RazorpayOrderId { get; set; }
        public string RazorpayPaymentId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreatePaymentOrderDTO
    {
        public int BookingId { get; set; }
    }

    public class VerifyPaymentDTO
    {
        [Required(ErrorMessage = "Razorpay order id is required")]
        public string RazorpayOrderId { get; set; }

        [Required(ErrorMessage = "Razorpay payment id is required")]
        public string RazorpayPaymentId { get; set; }

        [Required(ErrorMessage = "Razorpay signature is required")]
        public string RazorpaySignature { get; set; }
    }
}
