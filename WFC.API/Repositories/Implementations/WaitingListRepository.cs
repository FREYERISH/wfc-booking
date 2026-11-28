using Microsoft.EntityFrameworkCore;
using WFC.API.Data;
using WFC.API.Models.Entities;
using WFC.API.Repositories.Interfaces;
using WFC.API.Utilities;

namespace WFC.API.Repositories.Implementations
{
    public class WaitingListRepository : IWaitingListRepository
    {
        private readonly ApplicationDbContext _context;

        public WaitingListRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WaitingList> GetByIdAsync(int waitingListId)
        {
            return await _context.WaitingLists
                .Include(w => w.Match)
                .FirstOrDefaultAsync(w => w.WaitingListId == waitingListId);
        }

        public async Task<IEnumerable<WaitingList>> GetByMatchIdAsync(int matchId)
        {
            return await _context.WaitingLists
                .Where(w => w.MatchId == matchId)
                .Include(w => w.Match)
                .OrderBy(w => w.Position)
                .ToListAsync();
        }

        public async Task<IEnumerable<WaitingList>> GetActiveByMatchIdAsync(int matchId)
        {
            return await _context.WaitingLists
                .Where(w => w.MatchId == matchId &&
                           w.Status == Constants.WaitingListStatusActive)
                .Include(w => w.Match)
                .OrderBy(w => w.Position)
                .ToListAsync();
        }

        public async Task<WaitingList> CreateAsync(WaitingList waitingList)
        {
            waitingList.JoinedAt = DateTime.Now;
            waitingList.Status = Constants.WaitingListStatusActive;

            _context.WaitingLists.Add(waitingList);
            await _context.SaveChangesAsync();
            return waitingList;
        }

        public async Task<WaitingList> UpdateAsync(WaitingList waitingList)
        {
            _context.WaitingLists.Update(waitingList);
            await _context.SaveChangesAsync();
            return waitingList;
        }

        public async Task<bool> DeleteAsync(int waitingListId)
        {
            var waitingList = await _context.WaitingLists.FindAsync(waitingListId);
            if (waitingList == null) return false;

            _context.WaitingLists.Remove(waitingList);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetNextPositionAsync(int matchId)
        {
            var maxPosition = await _context.WaitingLists
                .Where(w => w.MatchId == matchId)
                .MaxAsync(w => (int?)w.Position);

            return (maxPosition ?? 0) + 1;
        }

        public async Task<WaitingList> GetNextInQueueAsync(int matchId)
        {
            return await _context.WaitingLists
                .Where(w => w.MatchId == matchId &&
                           w.Status == Constants.WaitingListStatusActive)
                .OrderBy(w => w.Position)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsForMatchAsync(int matchId, string email)
        {
            return await _context.WaitingLists
                .AnyAsync(w => w.MatchId == matchId &&
                              w.Email == email &&
                              w.Status == Constants.WaitingListStatusActive);
        }

        public async Task<IEnumerable<WaitingList>> GetExpiredNotificationsAsync()
        {
            var currentTime = DateTime.Now;
            return await _context.WaitingLists
                .Where(w => w.Status == Constants.WaitingListStatusNotified &&
                           w.ExpiryTime.HasValue &&
                           w.ExpiryTime.Value < currentTime)
                .Include(w => w.Match)
                .ToListAsync();
        }
    }
}