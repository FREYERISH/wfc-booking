namespace WFC.API.Models.Responses
{
    public class PaymentResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int BookingId { get; set; }
        public string TransactionId { get; set; }
    }
}