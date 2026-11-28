namespace WFC.API.Services.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendBookingConfirmationEmailAsync(string toEmail, string playerName, string matchDetails, string bookingId, decimal amount);
        Task<bool> SendBookingCancellationEmailAsync(string toEmail, string playerName, string matchDetails, decimal refundAmount);
        Task<bool> SendWaitingListNotificationAsync(string toEmail, string playerName, string matchDetails);
        Task<bool> SendPaymentReceiptAsync(string toEmail, string playerName, string matchDetails, string transactionId, decimal amount);
    }
}