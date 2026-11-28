namespace WFC.API.Models.Responses
{
    public class BookingResponse
    {
        public int BookingId { get; set; }
        public string RazorpayOrderId { get; set; }
        public string RazorpayKey { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string PlayerName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }
}