using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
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

    // PUT: api/Match/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMatch(int? id, Match match)
    {
        if (id != match.Id)
        {
            return BadRequest();
        }

        _context.Entry(match).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MatchExists(id))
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

    // POST: api/Match
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Match>> PostMatch(Match match)
    {
        _context.Matches.Add(match);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMatch", new { id = match.Id }, match);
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
