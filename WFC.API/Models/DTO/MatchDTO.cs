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
        public DateTime MatchDate { get; set; }
        public string Location { get; set; }
        public int TotalSlots { get; set; }
        public decimal PricePerSlot { get; set; }
        public string Description { get; set; }
    }

    public class UpdateMatchDTO
    {
        public DateTime? MatchDate { get; set; }
        public string Location { get; set; }
        public int? TotalSlots { get; set; }
        public decimal? PricePerSlot { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
    }
}