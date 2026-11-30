using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class PlayerStatsController : ControllerBase
{
    private readonly AppDbContext _context;
    public PlayerStatsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Matches (Public - no [Authorize] here)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetMatches() { ... }

    // POST: api/Matches (Protected)
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<MatchDto>> PostMatch(MatchDto matchDto) { ... }

    // PUT: api/Matches/5 (Protected)
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMatch(int id, MatchDto matchDto) { ... }

    // DELETE: api/Matches/5 (Protected)
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMatch(int id) { ... }

    // GET: api/PlayerStats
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

    // GET: api/PlayerStats/5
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

    // PUT: api/PlayerStat/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPlayerStat(int? id, PlayerStat playerstat)
    {
        if (id != playerstat.Id)
        {
            return BadRequest();
        }

        _context.Entry(playerstat).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PlayerStatExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/PlayerStat
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<PlayerStat>> PostPlayerStat(PlayerStat playerstat)
    {
        _context.PlayerStats.Add(playerstat);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPlayerStat", new { id = playerstat.Id }, playerstat);
    }

    // DELETE: api/PlayerStat/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlayerStat(int? id)
    {
        var playerstat = await _context.PlayerStats.FindAsync(id);
        if (playerstat == null)
        {
            return NotFound();
        }

        _context.PlayerStats.Remove(playerstat);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PlayerStatExists(int? id)
    {
        return _context.PlayerStats.Any(e => e.Id == id);
    }
}
