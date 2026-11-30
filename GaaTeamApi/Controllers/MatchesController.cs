using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MatchesController : ControllerBase
{
    private readonly AppDbContext _context;
    public MatchesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Matches
    [HttpGet]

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
    public async Task<ActionResult<IEnumerable<MatchDto>>> GetMatches()
    {
        return await _context.Matches
            .Select(m => new MatchDto
            {
                Id = m.Id,
                Opponent = m.Opponent,
                MatchDate = m.MatchDate,
                Competition = m.Competition,
                HomeScore = m.HomeScore,
                AwayScore = m.AwayScore
            })
            .ToListAsync();
    }

    // GET: api/Matches/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MatchDto>> GetMatch(int id)
    {
        var match = await _context.Matches
            .Select(m => new MatchDto
            {
                Id = m.Id,
                Opponent = m.Opponent,
                MatchDate = m.MatchDate,
                Competition = m.Competition,
                HomeScore = m.HomeScore,
                AwayScore = m.AwayScore
            })
            .FirstOrDefaultAsync(m => m.Id == id);

        if (match == null) return NotFound();
        return match;
    }

    // POST: api/Matches
    [HttpPost]
    public async Task<ActionResult<MatchDto>> PostMatch(MatchDto matchDto)
    {
        var match = new Match
        {
            Opponent = matchDto.Opponent,
            MatchDate = matchDto.MatchDate,
            Competition = matchDto.Competition,
            HomeScore = matchDto.HomeScore,
            AwayScore = matchDto.AwayScore
        };

        _context.Matches.Add(match);
        await _context.SaveChangesAsync();

        var resultDto = new MatchDto
        {
            Id = match.Id,
            Opponent = match.Opponent,
            MatchDate = match.MatchDate,
            Competition = match.Competition,
            HomeScore = match.HomeScore,
            AwayScore = match.AwayScore
        };

        return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, resultDto);
    }

    // PUT: api/Matches/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMatch(int id, MatchDto matchDto)
    {
        if (id != matchDto.Id) return BadRequest();

        var match = new Match
        {
            Id = matchDto.Id,
            Opponent = matchDto.Opponent,
            MatchDate = matchDto.MatchDate,
            Competition = matchDto.Competition,
            HomeScore = matchDto.HomeScore,
            AwayScore = matchDto.AwayScore
        };

        _context.Entry(match).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MatchExists(id)) return NotFound();
            else throw;
        }

        return NoContent();
    }

    // DELETE: api/Match/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMatch(int? id)
    {
        var match = await _context.Matches.FindAsync(id);
        if (match == null)
        {
            return NotFound();
        }

        _context.Matches.Remove(match);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MatchExists(int? id)
    {
        return _context.Matches.Any(e => e.Id == id);
    }
}
