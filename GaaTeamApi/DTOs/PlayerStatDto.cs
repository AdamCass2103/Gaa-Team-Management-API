namespace GaaTeamApi.DTOs;

public class PlayerStatDto
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int MatchId { get; set; }
    public int Goals { get; set; }
    public int Points { get; set; }
    public int MinutesPlayed { get; set; }
}