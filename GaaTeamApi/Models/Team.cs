using System.Numerics;

namespace GaaTeamApi.Models;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Manager { get; set; }
    public string? HomeGround { get; set; }
    public string? Division { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();
}