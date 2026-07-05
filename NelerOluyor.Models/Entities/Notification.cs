namespace NelerOluyor.Models.Entities;

public class Notification
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; } // The user receiving the notification
    public User User { get; set; } = null!;
    
    public string Type { get; set; } = string.Empty; // e.g. "Mention", "Reply"
    public string Message { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty; // The page where this happened
    
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
