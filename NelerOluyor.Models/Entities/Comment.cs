namespace NelerOluyor.Models.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty; // e.g. "github.com/torvalds/linux"
    public string Content { get; set; } = string.Empty;

    // Threaded yorum desteği: null ise ana yorum, dolu ise cevap
    public Guid? ParentCommentId { get; set; }
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();

    // Reactions artık Reaction tablosundan aggregation ile hesaplanıyor.
    // Upvotes/Downvotes alanları kaldırıldı — VoteCommentEndpoint hiç güncellemiyordu.

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
