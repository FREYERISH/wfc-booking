using System.ComponentModel.DataAnnotations;

namespace WFC.API.Models.DTOs
{
    public class WaitingListDTO
    {
        public int WaitingListId { get; set; }
        public int MatchId { get; set; }
        public string PlayerName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int NumberOfPlayers { get; set; }
        public int Position { get; set; }
        public string Status { get; set; }
        public DateTime JoinedAt { get; set; }
    }

    public class AddToWaitingListDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "A valid match must be selected")]
        public int MatchId { get; set; }

        [Required(ErrorMessage = "Player name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Player name must be 2-100 characters")]
        public string PlayerName { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be 10 digits")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "A valid email is required")]
        public string Email { get; set; }

        [Range(1, 20, ErrorMessage = "Number of players must be between 1 and 20")]
        public int NumberOfPlayers { get; set; }
    }
}