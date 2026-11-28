using System.ComponentModel.DataAnnotations;

namespace WFC.API.Models.DTOs
{
    public class MatchDTO
    {
        public int MatchId { get; set; }
        public DateTime MatchDate { get; set; }
        public string Location { get; set; }
        public int TotalSlots { get; set; }
        public int AvailableSlots { get; set; }
        public decimal PricePerSlot { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public List<string> BookedPlayerNames { get; set; }
    }

    public class CreateMatchDTO
    {
        [Required(ErrorMessage = "Match date is required")]
        public DateTime MatchDate { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200, MinimumLength = 2)]
        public string Location { get; set; }

        [Range(1, 100, ErrorMessage = "Total slots must be between 1 and 100")]
        public int TotalSlots { get; set; }

        [Range(0, 100000, ErrorMessage = "Price per slot must be zero or more")]
        public decimal PricePerSlot { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }
    }

    public class UpdateMatchDTO
    {
        // All optional (partial update). Validation only runs on the fields that are provided.
        public DateTime? MatchDate { get; set; }

        [StringLength(200, MinimumLength = 2)]
        public string Location { get; set; }

        [Range(1, 100, ErrorMessage = "Total slots must be between 1 and 100")]
        public int? TotalSlots { get; set; }

        [Range(0, 100000, ErrorMessage = "Price per slot must be zero or more")]
        public decimal? PricePerSlot { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        public bool? IsActive { get; set; }
    }
}