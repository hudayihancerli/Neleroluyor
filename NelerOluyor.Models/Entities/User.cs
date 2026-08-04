using NelerOluyor.Shared.Constants;

namespace NelerOluyor.Models.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    
    // Roles: Admin, User vb.
    public string Role { get; set; } = UserRoles.User;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public UserDetail? Detail { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
}
