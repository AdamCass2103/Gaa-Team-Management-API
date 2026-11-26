using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GaaTeamApi.Models;
using GaaTeamApi.Data;

[Route("api/[controller]")]
[ApiController]
public class PlayerStatsController : ControllerBase
{
    private readonly AppDbContext _context;
    public PlayerStatsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/PlayerStat
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerStat>>> GetPlayerStat()
    {
        return await _context.PlayerStats.ToListAsync();
    }

    // GET: api/PlayerStat/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerStat>> GetPlayerStat(int id)
    {
        var playerstat = await _context.PlayerStats.FindAsync(id);

        if (playerstat == null)
        {
            return NotFound();
        }

        return playerstat;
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
