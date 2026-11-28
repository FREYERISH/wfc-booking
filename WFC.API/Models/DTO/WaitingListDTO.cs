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
        public int MatchId { get; set; }
        public string PlayerName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int NumberOfPlayers { get; set; }
    }
}