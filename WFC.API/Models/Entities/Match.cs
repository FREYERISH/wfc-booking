using System.ComponentModel.DataAnnotations;

namespace WFC.API.Models.Entities
{
    public class Match
    {
        [Key]
        public int MatchId { get; set; }
        
        [Required]
        public DateTime MatchDate { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Location { get; set; }
        
        [Required]
        public int TotalSlots { get; set; }
        
        [Required]
        public int AvailableSlots { get; set; }
        
        [Required]
        public decimal PricePerSlot { get; set; }
        
        [MaxLength(500)]
        public string Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<WaitingList> WaitingLists { get; set; }
    }
}
