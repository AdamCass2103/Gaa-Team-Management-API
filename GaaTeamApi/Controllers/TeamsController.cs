using GaaTeamApi.Data;
using GaaTeamApi.DTOs;
using GaaTeamApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _context;
    public TeamsController(AppDbContext context)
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

    [Authorize(Roles = "Manager")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeam(int id) { ... }

    // GET: api/Teams
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamDto>>> GetTeams()
    {
        return await _context.Teams
            .Select(t => new TeamDto
            {
                Id = t.Id,
                Name = t.Name,
                Manager = t.Manager,
                HomeGround = t.HomeGround,
                Division = t.Division
            })
            .ToListAsync();
    }

    // GET: api/Teams/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamDto>> GetTeam(int id)
    {
        var team = await _context.Teams
            .Select(t => new TeamDto
            {
                Id = t.Id,
                Name = t.Name,
                Manager = t.Manager,
                HomeGround = t.HomeGround,
                Division = t.Division
            })
            .FirstOrDefaultAsync(t => t.Id == id);

        if (team == null)
        {
            return NotFound();
        }

        return team;
    }

    // PUT: api/Teams/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTeam(int id, TeamDto teamDto)
    {
        if (id != teamDto.Id)
        {
            return BadRequest();
        }

        // Map the DTO to the actual Database Entity
        var team = new Team
        {
            Id = teamDto.Id,
            Name = teamDto.Name,
            Manager = teamDto.Manager,
            HomeGround = teamDto.HomeGround,
            Division = teamDto.Division
        };

        _context.Entry(team).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TeamExists(id))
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

    // POST: api/Teams
    [HttpPost]
    public async Task<ActionResult<TeamDto>> PostTeam(TeamDto teamDto)
    {
        // Map DTO to Entity
        var team = new Team
        {
            Name = teamDto.Name,
            Manager = teamDto.Manager,
            HomeGround = teamDto.HomeGround,
            Division = teamDto.Division
        };

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        // Map Entity back to DTO (This prevents the circular reference crash)
        var resultDto = new TeamDto
        {
            Id = team.Id,
            Name = team.Name,
            Manager = team.Manager,
            HomeGround = team.HomeGround,
            Division = team.Division
        };

        return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, resultDto);
    }

    // DELETE: api/Team/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeam(int? id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team == null)
        {
            return NotFound();
        }

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TeamExists(int? id)
    {
        return _context.Teams.Any(e => e.Id == id);
    }
}
