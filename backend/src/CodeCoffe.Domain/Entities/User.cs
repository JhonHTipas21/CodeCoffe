namespace CodeCoffe.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string StreamKey { get; set; } = Guid.NewGuid().ToString("N");
    public UserRole Role { get; set; } = UserRole.Viewer;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties for relationships would go here
}

public enum UserRole
{
    Viewer,
    Streamer,
    Moderator,
    Admin
}
