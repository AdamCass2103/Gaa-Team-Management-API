namespace GaaTeamApi.Models;

public class PlayerStat
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player? Player { get; set; }

    public int MatchId { get; set; }
    public Match? Match { get; set; }

    public int Goals { get; set; }
    public int Points { get; set; }
    public int MinutesPlayed { get; set; }
}