// Controllers/MatchController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WFC.API.Models.DTOs;
using WFC.API.Services.Interfaces;

namespace WFC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly IMatchService _matchService;
        private readonly ILogger<MatchController> _logger;

        public MatchController(IMatchService matchService, ILogger<MatchController> logger)
        {
            _matchService = matchService;
            _logger = logger;
        }

        /// <summary>
        /// Get all matches (Admin only)
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllMatches()
        {
            var result = await _matchService.GetAllMatchesAsync();

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get upcoming matches (Public - for booking page)
        /// </summary>
        [HttpGet("upcoming")]
        [AllowAnonymous]
        public async Task<IActionResult> GetUpcomingMatches()
        {
            var result = await _matchService.GetUpcomingMatchesAsync();

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get match by ID (Public - for booking page)
        /// </summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMatchById(int id)
        {
            var result = await _matchService.GetMatchByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get match details for booking page (Public)
        /// Includes player names and available slots
        /// </summary>
        [HttpGet("{id}/booking-details")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMatchDetailsForBooking(int id)
        {
            var result = await _matchService.GetMatchDetailsForBookingAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Create new match (Admin only)
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateMatch([FromBody] CreateMatchDTO createMatchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _matchService.CreateMatchAsync(createMatchDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(
                nameof(GetMatchById),
                new { id = result.Data.MatchId },
                result);
        }

        /// <summary>
        /// Update match (Admin only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateMatch(int id, [FromBody] UpdateMatchDTO updateMatchDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _matchService.UpdateMatchAsync(id, updateMatchDto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete match (Admin only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var result = await _matchService.DeleteMatchAsync(id);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get shareable booking link for match (Admin)
        /// </summary>
        [HttpGet("{id}/booking-link")]
        [Authorize]
        public IActionResult GetBookingLink(int id)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var bookingLink = $"{baseUrl}/booking/{id}";

            return Ok(new
            {
                matchId = id,
                bookingLink = bookingLink,
                message = "Share this link in WhatsApp group"
            });
        }
    }
}