using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WFC.API.Models.Entities
{
    public class WaitingList
    {
        [Key]
        public int WaitingListId { get; set; }
        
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
        public int Position { get; set; }
        
        [MaxLength(20)]
        public string Status { get; set; } = "Active";
        
        public DateTime? NotifiedAt { get; set; }
        
        public DateTime JoinedAt { get; set; } = DateTime.Now;
        
        public DateTime? ExpiryTime { get; set; }
        
        [ForeignKey("MatchId")]
        public virtual Match Match { get; set; }
    }
}
