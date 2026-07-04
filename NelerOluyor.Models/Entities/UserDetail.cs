namespace NelerOluyor.Models.Entities;

public class UserDetail
{
    public Guid Id { get; set; }
    
    // 1-to-1 relationship with User
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    // Avatar image URL or Base64 (can be the first letter logic initially, but stored or computed)
    public string? AvatarUrl { get; set; }
    
    // Additional columns for email sending preferences or user details
    public bool ReceiveNewsletter { get; set; } = true;
    public bool ReceiveNotifications { get; set; } = true;
    
    // Password reset flow
    public string? ResetCode { get; set; }
    public DateTime? ResetCodeExpires { get; set; }
}
