// Controllers/WaitingListController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WFC.API.Models.DTOs;
using WFC.API.Repositories.Interfaces;

namespace WFC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WaitingListController : ControllerBase
    {
        private readonly IWaitingListRepository _waitingListRepository;
        private readonly ILogger<WaitingListController> _logger;

        public WaitingListController(
            IWaitingListRepository waitingListRepository,
            ILogger<WaitingListController> logger)
        {
            _waitingListRepository = waitingListRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get waiting list for a match (Public)
        /// Shows all people waiting in queue
        /// </summary>
        [HttpGet("match/{matchId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetWaitingListByMatchId(int matchId)
        {
            try
            {
                var waitingList = await _waitingListRepository.GetByMatchIdAsync(matchId);

                var result = waitingList.Select(w => new WaitingListDTO
                {
                    WaitingListId = w.WaitingListId,
                    MatchId = w.MatchId,
                    PlayerName = w.PlayerName,
                    MobileNumber = w.MobileNumber,
                    Email = w.Email,
                    NumberOfPlayers = w.NumberOfPlayers,
                    Position = w.Position,
                    Status = w.Status,
                    JoinedAt = w.JoinedAt
                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = result,
                    totalWaiting = result.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting waiting list for match {MatchId}", matchId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving waiting list"
                });
            }
        }

        /// <summary>
        /// Get active waiting list for a match (Public)
        /// Only shows active entries (not notified/converted/expired)
        /// </summary>
        [HttpGet("match/{matchId}/active")]
        [AllowAnonymous]
        public async Task<IActionResult> GetActiveWaitingList(int matchId)
        {
            try
            {
                var waitingList = await _waitingListRepository.GetActiveByMatchIdAsync(matchId);

                var result = waitingList.Select(w => new WaitingListDTO
                {
                    WaitingListId = w.WaitingListId,
                    MatchId = w.MatchId,
                    PlayerName = w.PlayerName,
                    MobileNumber = w.MobileNumber,
                    Email = w.Email,
                    NumberOfPlayers = w.NumberOfPlayers,
                    Position = w.Position,
                    Status = w.Status,
                    JoinedAt = w.JoinedAt
                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = result,
                    totalWaiting = result.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active waiting list for match {MatchId}", matchId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error retrieving waiting list"
                });
            }
        }

        /// <summary>
        /// Check if user is on waiting list (Public)
        /// User can check their position in queue
        /// </summary>
        [HttpGet("check")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckWaitingListStatus([FromQuery] int matchId, [FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Email is required"
                });
            }

            try
            {
                var exists = await _waitingListRepository.ExistsForMatchAsync(matchId, email);

                if (!exists)
                {
                    return Ok(new
                    {
                        success = true,
                        isWaiting = false,
                        message = "You are not on the waiting list"
                    });
                }

                var waitingList = await _waitingListRepository.GetByMatchIdAsync(matchId);
                var userEntry = waitingList.FirstOrDefault(w => w.Email == email);

                return Ok(new
                {
                    success = true,
                    isWaiting = true,
                    position = userEntry?.Position ?? 0,
                    status = userEntry?.Status ?? "",
                    message = $"You are at position {userEntry?.Position} in the queue"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking waiting list status");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error checking status"
                });
            }
        }

        /// <summary>
        /// Add to waiting list (Public)
        /// Usually called automatically by BookingService when match is full
        /// But can also be called directly
        /// </summary>
        [HttpPost("add")]
        [AllowAnonymous]
        public async Task<IActionResult> AddToWaitingList([FromBody] AddToWaitingListDTO addDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Check if already on waiting list
                var exists = await _waitingListRepository.ExistsForMatchAsync(addDto.MatchId, addDto.Email);
                if (exists)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "You are already on the waiting list for this match"
                    });
                }

                var position = await _waitingListRepository.GetNextPositionAsync(addDto.MatchId);

                var waitingListEntry = new Models.Entities.WaitingList
                {
                    MatchId = addDto.MatchId,
                    PlayerName = addDto.PlayerName,
                    MobileNumber = addDto.MobileNumber,
                    Email = addDto.Email,
                    NumberOfPlayers = addDto.NumberOfPlayers,
                    Position = position,
                    Status = "Active"
                };

                var created = await _waitingListRepository.CreateAsync(waitingListEntry);

                return Ok(new
                {
                    success = true,
                    message = $"Added to waiting list at position {position}",
                    data = new WaitingListDTO
                    {
                        WaitingListId = created.WaitingListId,
                        MatchId = created.MatchId,
                        PlayerName = created.PlayerName,
                        Position = created.Position,
                        Status = created.Status
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding to waiting list");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error adding to waiting list"
                });
            }
        }

        /// <summary>
        /// Remove from waiting list (Public)
        /// User can remove themselves from queue
        /// </summary>
        [HttpDelete("{waitingListId}")]
        [AllowAnonymous]
        public async Task<IActionResult> RemoveFromWaitingList(int waitingListId)
        {
            try
            {
                var result = await _waitingListRepository.DeleteAsync(waitingListId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Waiting list entry not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Removed from waiting list"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing from waiting list {WaitingListId}", waitingListId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error removing from waiting list"
                });
            }
        }

        /// <summary>
        /// Get next person in queue for a match (Admin)
        /// Used when processing waiting list
        /// </summary>
        [HttpGet("match/{matchId}/next")]
        [Authorize]
        public async Task<IActionResult> GetNextInQueue(int matchId)
        {
            try
            {
                var next = await _waitingListRepository.GetNextInQueueAsync(matchId);

                if (next == null)
                {
                    return Ok(new
                    {
                        success = true,
                        data = (object)null,
                        message = "No one in queue"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = new WaitingListDTO
                    {
                        WaitingListId = next.WaitingListId,
                        MatchId = next.MatchId,
                        PlayerName = next.PlayerName,
                        MobileNumber = next.MobileNumber,
                        Email = next.Email,
                        NumberOfPlayers = next.NumberOfPlayers,
                        Position = next.Position,
                        Status = next.Status
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting next in queue for match {MatchId}", matchId);
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error getting next in queue"
                });
            }
        }
    }
}