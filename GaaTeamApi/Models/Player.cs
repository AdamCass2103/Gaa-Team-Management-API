namespace GaaTeamApi.Models;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Position { get; set; }
    public int? JerseyNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }

    public int TeamId { get; set; }
    public Team? Team { get; set; }

    public ICollection<PlayerStat> Stats { get; set; } = new List<PlayerStat>();
}