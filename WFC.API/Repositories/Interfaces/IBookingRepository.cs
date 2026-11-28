using WFC.API.Models.Entities;

namespace WFC.API.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> GetByIdAsync(int bookingId);
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<IEnumerable<Booking>> GetByMatchIdAsync(int matchId);
        Task<IEnumerable<Booking>> GetByEmailAsync(string email);
        Task<IEnumerable<Booking>> GetByMobileNumberAsync(string mobileNumber);
        Task<Booking> CreateAsync(Booking booking);
        Task<Booking> UpdateAsync(Booking booking);
        Task<bool> DeleteAsync(int bookingId);
        Task<IEnumerable<Booking>> GetExpiredPendingBookingsAsync();
        Task<bool> BookingExistsForMatchAsync(int matchId, string email);
        Task<int> GetConfirmedBookingsCountForMatchAsync(int matchId);
    }
}