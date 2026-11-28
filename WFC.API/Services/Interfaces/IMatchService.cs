using WFC.API.Models.DTOs;
using WFC.API.Models.Responses;

namespace WFC.API.Services.Interfaces
{
    public interface IMatchService
    {
        Task<ApiResponse<MatchDTO>> GetMatchByIdAsync(int matchId);
        Task<ApiResponse<IEnumerable<MatchDTO>>> GetAllMatchesAsync();
        Task<ApiResponse<IEnumerable<MatchDTO>>> GetUpcomingMatchesAsync();
        Task<ApiResponse<MatchDTO>> CreateMatchAsync(CreateMatchDTO createMatchDto);
        Task<ApiResponse<MatchDTO>> UpdateMatchAsync(int matchId, UpdateMatchDTO updateMatchDto);
        Task<ApiResponse<bool>> DeleteMatchAsync(int matchId);
        Task<ApiResponse<MatchDTO>> GetMatchDetailsForBookingAsync(int matchId);
    }
}