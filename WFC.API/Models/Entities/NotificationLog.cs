using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WFC.API.Models.Entities
{
    public class NotificationLog
    {
        [Key]
        public int NotificationId { get; set; }
        
        public int? BookingId { get; set; }
        
        public int? MatchId { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string NotificationType { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Recipient { get; set; }
        
        public string Message { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Status { get; set; }
        
        public DateTime? SentAt { get; set; }
        
        [MaxLength(500)]
        public string ErrorMessage { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
        
        [ForeignKey("MatchId")]
        public virtual Match Match { get; set; }
    }
}
