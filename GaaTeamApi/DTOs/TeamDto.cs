namespace GaaTeamApi.DTOs;

public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Manager { get; set; }
    public string? HomeGround { get; set; }
    public string? Division { get; set; }
}