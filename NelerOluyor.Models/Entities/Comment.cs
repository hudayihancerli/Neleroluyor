namespace NelerOluyor.Models.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty; // e.g. "github.com/torvalds/linux"
    public string Content { get; set; } = string.Empty;
    
    public int Upvotes { get; set; } = 0;
    public int Downvotes { get; set; } = 0;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
