namespace WFC.API.Services.Interfaces
{
    public interface IWhatsAppService
    {
        Task<bool> SendBookingNotificationToAdminAsync(string playerName, string matchDetails, int totalBookings, int availableSlots);
        Task<bool> SendCancellationNotificationToAdminAsync(string playerName, string matchDetails, int availableSlots);
        Task<bool> SendMatchSummaryToAdminAsync(int matchId, string matchDetails, List<string> playerNames, int totalBookings);
    }
}