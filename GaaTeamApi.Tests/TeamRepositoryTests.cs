using GaaTeamApi.Data;
using GaaTeamApi.Models;
using GaaTeamApi.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;
using System.Threading.Tasks;

namespace GaaTeamApi.Tests
{
    public class TeamRepositoryTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_" + System.Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_ShouldAddTeamToDatabase()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TeamRepository(context);
            var team = new Team { Name = "Test Team", Manager = "Test Manager" };

            // Act
            await repository.AddAsync(team);

            // Assert
            var savedTeam = await context.Teams.FirstOrDefaultAsync();
            Assert.NotNull(savedTeam);
            Assert.Equal("Test Team", savedTeam.Name);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllTeams()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            context.Teams.Add(new Team { Name = "Team A" });
            context.Teams.Add(new Team { Name = "Team B" });
            await context.SaveChangesAsync();
            var repository = new TeamRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }
    }
}