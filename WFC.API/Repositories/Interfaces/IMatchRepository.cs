using WFC.API.Models.Entities;

namespace WFC.API.Repositories.Interfaces
{
    public interface IMatchRepository
    {
        Task<Match> GetByIdAsync(int matchId);
        Task<IEnumerable<Match>> GetAllAsync();
        Task<IEnumerable<Match>> GetActiveMatchesAsync();
        Task<IEnumerable<Match>> GetUpcomingMatchesAsync();
        Task<Match> CreateAsync(Match match);
        Task<Match> UpdateAsync(Match match);
        Task<bool> DeleteAsync(int matchId);
        Task<bool> UpdateAvailableSlotsAsync(int matchId, int slotsToDeduct);
        Task<bool> RestoreSlotsAsync(int matchId, int slotsToRestore);
        Task<List<string>> GetBookedPlayerNamesAsync(int matchId);

        Task<int> DeactivateCompletedMatchesAsync();
    }
}