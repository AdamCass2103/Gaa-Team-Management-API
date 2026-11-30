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
    public class PlayersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlayersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Players (Public)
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

        // GET: api/Players/5 (Public)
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

        // PUT: api/Players/5 (Protected)
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlayer(int id, PlayerDto playerDto)
        {
            if (id != playerDto.Id) return BadRequest();

            var player = new Player
            {
                Id = playerDto.Id,
                FirstName = playerDto.FirstName,
                LastName = playerDto.LastName,
                Position = playerDto.Position,
                JerseyNumber = playerDto.JerseyNumber,
                TeamId = playerDto.TeamId
            };

            _context.Entry(player).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/Players (Protected)
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<PlayerDto>> PostPlayer(PlayerDto playerDto)
        {
            var player = new Player
            {
                FirstName = playerDto.FirstName,
                LastName = playerDto.LastName,
                Position = playerDto.Position,
                JerseyNumber = playerDto.JerseyNumber,
                TeamId = playerDto.TeamId
            };

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            var resultDto = new PlayerDto
            {
                Id = player.Id,
                FirstName = player.FirstName,
                LastName = player.LastName,
                Position = player.Position,
                JerseyNumber = player.JerseyNumber,
                TeamId = player.TeamId
            };

            return CreatedAtAction(nameof(GetPlayer), new { id = player.Id }, resultDto);
        }

        // DELETE: api/Players/5 (Protected - Manager Only)
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return NotFound();

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PlayerExists(int id)
        {
            return _context.Players.Any(e => e.Id == id);
        }
    }
}