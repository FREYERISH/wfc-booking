using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WFC.API.Models.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }
        
        [Required]
        public int BookingId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string RazorpayOrderId { get; set; }
        
        // Optional: filled in after the payment is completed/verified.
        [MaxLength(100)]
        public string? RazorpayPaymentId { get; set; }

        [MaxLength(200)]
        public string? RazorpaySignature { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [MaxLength(10)]
        public string Currency { get; set; } = "INR";
        
        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; }
        
        // Optional: these are only set once payment/refund events occur.
        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        [MaxLength(100)]
        public string? RefundId { get; set; }

        public decimal? RefundAmount { get; set; }

        [MaxLength(20)]
        public string? RefundStatus { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
    }
}
