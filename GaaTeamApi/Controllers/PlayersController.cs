using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class PlayersController : ControllerBase
{
    private readonly AppDbContext _context;
    public PlayersController(AppDbContext context)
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

    // GET: api/Players
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerDto>>> GetPlayers()
    {
        return await _context.Players
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Position = p.Position,
                JerseyNumber = p.JerseyNumber,
                TeamId = p.TeamId
            })
            .ToListAsync();
    }

    // GET: api/Players/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerDto>> GetPlayer(int id)
    {
        var player = await _context.Players
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Position = p.Position,
                JerseyNumber = p.JerseyNumber,
                TeamId = p.TeamId
            })
            .FirstOrDefaultAsync(p => p.Id == id);

        if (player == null) return NotFound();
        return player;
    }


    // PUT: api/Player/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPlayer(int? id, Player player)
    {
        if (id != player.Id)
        {
            return BadRequest();
        }

        _context.Entry(player).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PlayerExists(id))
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

    // POST: api/Player
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Player>> PostPlayer(Player player)
    {
        _context.Players.Add(player);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPlayer", new { id = player.Id }, player);
    }

    // DELETE: api/Player/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlayer(int? id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player == null)
        {
            return NotFound();
        }

        _context.Players.Remove(player);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PlayerExists(int? id)
    {
        return _context.Players.Any(e => e.Id == id);
    }
}
