namespace GaaTeamApi.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // We will hash passwords later
    public string Role { get; set; } = "Player"; // Default role
}