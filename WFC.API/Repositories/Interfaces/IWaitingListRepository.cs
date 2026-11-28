using WFC.API.Models.Entities;

namespace WFC.API.Repositories.Interfaces
{
    public interface IWaitingListRepository
    {
        Task<WaitingList> GetByIdAsync(int waitingListId);
        Task<IEnumerable<WaitingList>> GetByMatchIdAsync(int matchId);
        Task<IEnumerable<WaitingList>> GetActiveByMatchIdAsync(int matchId);
        Task<WaitingList> CreateAsync(WaitingList waitingList);
        Task<WaitingList> UpdateAsync(WaitingList waitingList);
        Task<bool> DeleteAsync(int waitingListId);
        Task<int> GetNextPositionAsync(int matchId);
        Task<WaitingList> GetNextInQueueAsync(int matchId);
        Task<bool> ExistsForMatchAsync(int matchId, string email);
        Task<IEnumerable<WaitingList>> GetExpiredNotificationsAsync();
    }
}