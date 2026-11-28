// Repositories/Implementations/MatchRepository.cs
using Microsoft.EntityFrameworkCore;
using WFC.API.Data;
using WFC.API.Models.Entities;
using WFC.API.Repositories.Interfaces;

namespace WFC.API.Repositories.Implementations
{
    public class MatchRepository : IMatchRepository
    {
        private readonly ApplicationDbContext _context;

        public MatchRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Match> GetByIdAsync(int matchId)
        {
            return await _context.Matches
                .Include(m => m.Bookings)
                .FirstOrDefaultAsync(m => m.MatchId == matchId);
        }

        public async Task<IEnumerable<Match>> GetAllAsync()
        {
            return await _context.Matches
                .Include(m => m.Bookings)
                .OrderByDescending(m => m.MatchDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Match>> GetActiveMatchesAsync()
        {
            return await _context.Matches
                .Where(m => m.IsActive)
                .Include(m => m.Bookings)
                .OrderBy(m => m.MatchDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Match>> GetUpcomingMatchesAsync()
        {
            var currentDate = DateTime.Now;
            return await _context.Matches
                .Where(m => m.IsActive && m.MatchDate >= currentDate)
                .Include(m => m.Bookings)
                .OrderBy(m => m.MatchDate)
                .ToListAsync();
        }

        public async Task<Match> CreateAsync(Match match)
        {
            match.CreatedAt = DateTime.Now;
            match.UpdatedAt = DateTime.Now;
            match.AvailableSlots = match.TotalSlots; // Initialize available slots

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();
            return match;
        }

        public async Task<Match> UpdateAsync(Match match)
        {
            match.UpdatedAt = DateTime.Now;
            _context.Matches.Update(match);
            await _context.SaveChangesAsync();
            return match;
        }

        public async Task<bool> DeleteAsync(int matchId)
        {
            var match = await _context.Matches.FindAsync(matchId);
            if (match == null) return false;

            // Soft delete - just mark as inactive
            match.IsActive = false;
            match.UpdatedAt = DateTime.Now;

            var databaseName = _context.Database.GetDbConnection().Database;
            var serverName = _context.Database.GetDbConnection().DataSource;

            Console.WriteLine($"Database: {databaseName}");
            Console.WriteLine($"Server: {serverName}");
            Console.WriteLine($"Match ID: {matchId}");
            Console.WriteLine($"IsActive before save: {match.IsActive}");
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAvailableSlotsAsync(int matchId,int slotsToDeduct)
        {
            if (slotsToDeduct <= 0)
                return false;

            var currentTime = DateTime.Now;

            var affectedRows = await _context.Matches
                .Where(m =>
                    m.MatchId == matchId &&
                    m.IsActive &&
                    m.MatchDate >= currentTime &&
                    m.AvailableSlots >= slotsToDeduct)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        m => m.AvailableSlots,
                        m => m.AvailableSlots - slotsToDeduct)
                    .SetProperty(
                        m => m.UpdatedAt,
                        currentTime));

            return affectedRows > 0;
        }

        public async Task<bool> RestoreSlotsAsync(int matchId,int slotsToRestore)
        {
            if (slotsToRestore <= 0)
                return false;

            var currentTime = DateTime.Now;

            var affectedRows = await _context.Matches
                .Where(m => m.MatchId == matchId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        m => m.AvailableSlots,
                        m => m.AvailableSlots + slotsToRestore <= m.TotalSlots
                            ? m.AvailableSlots + slotsToRestore
                            : m.TotalSlots)
                    .SetProperty(
                        m => m.UpdatedAt,
                        currentTime));

            return affectedRows > 0;
        }

        public async Task<List<string>> GetBookedPlayerNamesAsync(int matchId)
        {
            return await _context.Bookings
                .Where(b => b.MatchId == matchId &&
                           b.BookingStatus == "Confirmed" &&
                           b.PaymentStatus == "Completed")
                .Select(b => b.PlayerName)
                .ToListAsync();
        }

        public async Task<int> DeactivateCompletedMatchesAsync()
        {
            var completedMatches = await _context.Matches
                .Where(m => m.IsActive && m.MatchDate < DateTime.Now)
                .ToListAsync();

            foreach (var match in completedMatches)
            {
                match.IsActive = false;
                match.UpdatedAt = DateTime.Now;
            }

            return await _context.SaveChangesAsync();
        }
    }
}