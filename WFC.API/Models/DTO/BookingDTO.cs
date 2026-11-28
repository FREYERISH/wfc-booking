namespace WFC.API.Models.DTOs
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int MatchId { get; set; }
        public string PlayerName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int NumberOfPlayers { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime BookingDate { get; set; }
        public MatchDTO Match { get; set; }
    }

    public class CreateBookingDTO
    {
        public int MatchId { get; set; }
        public string PlayerName { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int NumberOfPlayers { get; set; }
    }

    public class CancelBookingDTO
    {
        public int BookingId { get; set; }
        // Email used to make the booking. Must match, so a booking ID alone can't cancel someone else's booking.
        public string Email { get; set; }
        public string CancellationReason { get; set; }
    }
}