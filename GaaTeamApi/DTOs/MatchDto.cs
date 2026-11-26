namespace GaaTeamApi.DTOs;

public class MatchDto
{
    public int Id { get; set; }
    public string Opponent { get; set; } = string.Empty;
    public DateTime MatchDate { get; set; }
    public string? Competition { get; set; }
    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
}
