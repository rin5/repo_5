namespace PersonalFinanceApp.Models;

public class User
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Email { get; set; }
    public byte[]? AvatarData { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}