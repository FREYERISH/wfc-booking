using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WFC.API.Models.Entities
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        
        [Required]
        public int MatchId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string PlayerName { get; set; }
        
        [Required]
        [MaxLength(15)]
        public string MobileNumber { get; set; }
        
        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int NumberOfPlayers { get; set; } = 1;
        
        [Required]
        public decimal TotalAmount { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string BookingStatus { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; }
        
        // Optional: filled in after the booking row is created / after payment.
        [MaxLength(100)]
        public string? RazorpayOrderId { get; set; }

        [MaxLength(100)]
        public string? RazorpayPaymentId { get; set; }

        [MaxLength(200)]
        public string? RazorpaySignature { get; set; }
        
        public DateTime BookingDate { get; set; } = DateTime.Now;
        
        public DateTime? ExpiryTime { get; set; }
        
        public DateTime? CancellationDate { get; set; }
        
        // Optional: only set when the booking is cancelled.
        [MaxLength(500)]
        public string? CancellationReason { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        
        [ForeignKey("MatchId")]
        public virtual Match Match { get; set; }
        
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
