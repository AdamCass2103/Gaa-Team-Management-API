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
    public class TeamsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeamsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Teams (Public)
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

        // GET: api/Teams/5 (Public)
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

            if (team == null) return NotFound();

            return team;
        }

        // PUT: api/Teams/5 (Protected - Any logged-in user)
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTeam(int id, TeamDto teamDto)
        {
            if (id != teamDto.Id) return BadRequest();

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
                if (!TeamExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/Teams (Protected - Any logged-in user)
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<TeamDto>> PostTeam(TeamDto teamDto)
        {
            var team = new Team
            {
                Name = teamDto.Name,
                Manager = teamDto.Manager,
                HomeGround = teamDto.HomeGround,
                Division = teamDto.Division
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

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

        // DELETE: api/Teams/5 (Protected - MANAGER ONLY)
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null) return NotFound();

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TeamExists(int id)
        {
            return _context.Teams.Any(e => e.Id == id);
        }
    }
}