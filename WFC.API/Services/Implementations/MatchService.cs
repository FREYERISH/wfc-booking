using Humanizer;
using WFC.API.Models.DTOs;
using WFC.API.Models.Entities;
using WFC.API.Models.Responses;
using WFC.API.Repositories.Interfaces;
using WFC.API.Services.Interfaces;

namespace WFC.API.Services.Implementations
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ILogger<MatchService> _logger;

        public MatchService(IMatchRepository matchRepository, ILogger<MatchService> logger)
        {
            _matchRepository = matchRepository;
            _logger = logger;
        }

        public async Task<ApiResponse<MatchDTO>> GetMatchByIdAsync(int matchId)
        {
            try
            {
                var match = await _matchRepository.GetByIdAsync(matchId);
                if (match == null)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match not found");
                }

                var matchDto = MapToMatchDTO(match);
                return ApiResponse<MatchDTO>.SuccessResponse(matchDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting match by ID: {MatchId}", matchId);
                return ApiResponse<MatchDTO>.ErrorResponse("Error retrieving match", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<IEnumerable<MatchDTO>>> GetAllMatchesAsync()
        {
            try
            {
                var matches = await _matchRepository.GetAllAsync();
                var matchDtos = matches.Select(MapToMatchDTO).ToList();
                return ApiResponse<IEnumerable<MatchDTO>>.SuccessResponse(matchDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all matches");
                return ApiResponse<IEnumerable<MatchDTO>>.ErrorResponse("Error retrieving matches", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<IEnumerable<MatchDTO>>> GetUpcomingMatchesAsync()
        {
            try
            {
                var matches = await _matchRepository.GetUpcomingMatchesAsync();
                var matchDtos = matches.Select(MapToMatchDTO).ToList();
                return ApiResponse<IEnumerable<MatchDTO>>.SuccessResponse(matchDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting upcoming matches");
                return ApiResponse<IEnumerable<MatchDTO>>.ErrorResponse("Error retrieving upcoming matches", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<MatchDTO>> CreateMatchAsync(CreateMatchDTO createMatchDto)
        {
            try
            {
                // Validation
                if (createMatchDto.MatchDate < DateTime.Now)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match date cannot be in the past");
                }

                if (createMatchDto.TotalSlots <= 0)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Total slots must be greater than 0");
                }

                if (createMatchDto.PricePerSlot <= 0)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Price per slot must be greater than 0");
                }

                var match = new Match
                {
                    MatchDate = createMatchDto.MatchDate,
                    Location = createMatchDto.Location,
                    TotalSlots = createMatchDto.TotalSlots,
                    AvailableSlots = createMatchDto.TotalSlots,
                    PricePerSlot = createMatchDto.PricePerSlot,
                    Description = createMatchDto.Description,
                    IsActive = true
                };

                var createdMatch = await _matchRepository.CreateAsync(match);
                var matchDto = MapToMatchDTO(createdMatch);

                return ApiResponse<MatchDTO>.SuccessResponse(matchDto, "Match created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating match");
                return ApiResponse<MatchDTO>.ErrorResponse("Error creating match", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<MatchDTO>> UpdateMatchAsync(int matchId, UpdateMatchDTO updateMatchDto)
        {
            try
            {
                var match = await _matchRepository.GetByIdAsync(matchId);
                if (match == null)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match not found");
                }

                // Update only provided fields
                if (updateMatchDto.MatchDate.HasValue)
                {
                    if (updateMatchDto.MatchDate.Value < DateTime.Now)
                    {
                        
                        return ApiResponse<MatchDTO>.ErrorResponse("Match date cannot be in the past");
                    }
                    match.MatchDate = updateMatchDto.MatchDate.Value;
                }

                if (!string.IsNullOrEmpty(updateMatchDto.Location))
                    match.Location = updateMatchDto.Location;

                if (updateMatchDto.TotalSlots.HasValue)
                {
                    if (updateMatchDto.TotalSlots.Value < match.TotalSlots - match.AvailableSlots)
                    {
                        return ApiResponse<MatchDTO>.ErrorResponse("Cannot reduce total slots below already booked slots");
                    }
                    var difference = updateMatchDto.TotalSlots.Value - match.TotalSlots;
                    match.TotalSlots = updateMatchDto.TotalSlots.Value;
                    match.AvailableSlots += difference;
                }

                if (updateMatchDto.PricePerSlot.HasValue)
                {
                    if (updateMatchDto.PricePerSlot.Value <= 0)
                    {
                        return ApiResponse<MatchDTO>.ErrorResponse("Price per slot must be greater than 0");
                    }
                    match.PricePerSlot = updateMatchDto.PricePerSlot.Value;
                }

                if (!string.IsNullOrEmpty(updateMatchDto.Description))
                    match.Description = updateMatchDto.Description;

                if (updateMatchDto.IsActive.HasValue)
                    match.IsActive = updateMatchDto.IsActive.Value;

                var updatedMatch = await _matchRepository.UpdateAsync(match);
                var matchDto = MapToMatchDTO(updatedMatch);

                return ApiResponse<MatchDTO>.SuccessResponse(matchDto, "Match updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating match: {MatchId}", matchId);
                return ApiResponse<MatchDTO>.ErrorResponse("Error updating match", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<bool>> DeleteMatchAsync(int matchId)
        {
            try
            {
                var match = await _matchRepository.GetByIdAsync(matchId);
                if (match == null)
                {
                    return ApiResponse<bool>.ErrorResponse("Match not found");
                }

                // Check if there are confirmed bookings
                var bookedSlots = match.TotalSlots - match.AvailableSlots;
                if (bookedSlots > 0)
                {
                    return ApiResponse<bool>.ErrorResponse("Cannot delete match with confirmed bookings");
                }

                var result = await _matchRepository.DeleteAsync(matchId);
                return ApiResponse<bool>.SuccessResponse(result, "Match deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting match: {MatchId}", matchId);
                return ApiResponse<bool>.ErrorResponse("Error deleting match", new List<string> { ex.Message });
            }
        }

        public async Task<ApiResponse<MatchDTO>> GetMatchDetailsForBookingAsync(int matchId)
        {
            try
            {
                var match = await _matchRepository.GetByIdAsync(matchId);
                if (match == null)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match not found");
                }

                if (!match.IsActive)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match is not active");
                }

                if (match.MatchDate < DateTime.Now)
                {
                    return ApiResponse<MatchDTO>.ErrorResponse("Match has already occurred");
                }

                var matchDto = MapToMatchDTO(match);
                matchDto.BookedPlayerNames = await _matchRepository.GetBookedPlayerNamesAsync(matchId);

                return ApiResponse<MatchDTO>.SuccessResponse(matchDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting match details for booking: {MatchId}", matchId);
                return ApiResponse<MatchDTO>.ErrorResponse("Error retrieving match details", new List<string> { ex.Message });
            }
        }

        private MatchDTO MapToMatchDTO(Match match)
        {
            return new MatchDTO
            {
                MatchId = match.MatchId,
                MatchDate = match.MatchDate,
                Location = match.Location,
                TotalSlots = match.TotalSlots,
                AvailableSlots = match.AvailableSlots,
                PricePerSlot = match.PricePerSlot,
                Description = match.Description,
                IsActive = match.IsActive,
                BookedPlayerNames = new List<string>()
            };
        }
    }
}