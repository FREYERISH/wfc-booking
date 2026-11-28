using Microsoft.EntityFrameworkCore;
using WFC.API.Data;
using WFC.API.Models.Entities;
using WFC.API.Repositories.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Repositories.Implementations
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;

        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> GetByIdAsync(int bookingId)
        {
            return await _context.Bookings
                .Include(b => b.Match)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .Include(b => b.Match)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByMatchIdAsync(int matchId)
        {
            return await _context.Bookings
                .Where(b => b.MatchId == matchId)
                .Include(b => b.Match)
                .OrderBy(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByEmailAsync(string email)
        {
            return await _context.Bookings
                .Where(b => b.Email == email)
                .Include(b => b.Match)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByMobileNumberAsync(string mobileNumber)
        {
            return await _context.Bookings
                .Where(b => b.MobileNumber == mobileNumber)
                .Include(b => b.Match)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            booking.CreatedAt = DateTime.Now;
            booking.UpdatedAt = DateTime.Now;
            booking.BookingDate = DateTime.Now;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking> UpdateAsync(Booking booking)
        {
            booking.UpdatedAt = DateTime.Now;
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<bool> DeleteAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return false;

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Booking>> GetExpiredPendingBookingsAsync()
        {
            var currentTime = DateTime.Now;
            return await _context.Bookings
                .Where(b => b.BookingStatus == Constants.BookingStatusPending &&
                           b.PaymentStatus == Constants.PaymentStatusPending &&
                           b.ExpiryTime.HasValue &&
                           b.ExpiryTime.Value < currentTime)
                .Include(b => b.Match)
                .ToListAsync();
        }

        public async Task<bool> BookingExistsForMatchAsync(int matchId, string email)
        {
            return await _context.Bookings
                .AnyAsync(b => b.MatchId == matchId &&
                              b.Email == email &&
                              b.BookingStatus == Constants.BookingStatusConfirmed);
        }

        public async Task<int> GetConfirmedBookingsCountForMatchAsync(int matchId)
        {
            return await _context.Bookings
                .Where(b => b.MatchId == matchId &&
                           b.BookingStatus == Constants.BookingStatusConfirmed)
                .SumAsync(b => b.NumberOfPlayers);
        }
    }
}