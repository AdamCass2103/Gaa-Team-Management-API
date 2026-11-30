using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaaTeamApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerStatsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlayerStatsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/PlayerStats (Public)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerStatDto>>> GetPlayerStats()
        {
            return await _context.PlayerStats
                .Select(s => new PlayerStatDto
                {
                    Id = s.Id,
                    PlayerId = s.PlayerId,
                    MatchId = s.MatchId,
                    Goals = s.Goals,
                    Points = s.Points,
                    MinutesPlayed = s.MinutesPlayed
                })
                .ToListAsync();
        }

        // GET: api/PlayerStats/5 (Public)
        [HttpGet("{id}")]
        public async Task<ActionResult<PlayerStatDto>> GetPlayerStat(int id)
        {
            var stat = await _context.PlayerStats
                .Select(s => new PlayerStatDto
                {
                    Id = s.Id,
                    PlayerId = s.PlayerId,
                    MatchId = s.MatchId,
                    Goals = s.Goals,
                    Points = s.Points,
                    MinutesPlayed = s.MinutesPlayed
                })
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stat == null) return NotFound();

            return stat;
        }

        // PUT: api/PlayerStats/5 (Protected)
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlayerStat(int id, PlayerStatDto statDto)
        {
            if (id != statDto.Id) return BadRequest();

            var playerStat = new PlayerStat
            {
                Id = statDto.Id,
                PlayerId = statDto.PlayerId,
                MatchId = statDto.MatchId,
                Goals = statDto.Goals,
                Points = statDto.Points,
                MinutesPlayed = statDto.MinutesPlayed
            };

            _context.Entry(playerStat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerStatExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/PlayerStats (Protected)
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<PlayerStatDto>> PostPlayerStat(PlayerStatDto statDto)
        {
            var playerStat = new PlayerStat
            {
                PlayerId = statDto.PlayerId,
                MatchId = statDto.MatchId,
                Goals = statDto.Goals,
                Points = statDto.Points,
                MinutesPlayed = statDto.MinutesPlayed
            };

            _context.PlayerStats.Add(playerStat);
            await _context.SaveChangesAsync();

            var resultDto = new PlayerStatDto
            {
                Id = playerStat.Id,
                PlayerId = playerStat.PlayerId,
                MatchId = playerStat.MatchId,
                Goals = playerStat.Goals,
                Points = playerStat.Points,
                MinutesPlayed = playerStat.MinutesPlayed
            };

            return CreatedAtAction(nameof(GetPlayerStat), new { id = playerStat.Id }, resultDto);
        }

        // DELETE: api/PlayerStats/5 (Protected - Manager Only)
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayerStat(int id)
        {
            var playerStat = await _context.PlayerStats.FindAsync(id);
            if (playerStat == null) return NotFound();

            _context.PlayerStats.Remove(playerStat);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PlayerStatExists(int id)
        {
            return _context.PlayerStats.Any(e => e.Id == id);
        }
    }
}