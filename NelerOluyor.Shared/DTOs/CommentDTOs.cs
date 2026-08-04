namespace NelerOluyor.Shared.DTOs;

public class CommentDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public Guid? ParentCommentId { get; set; }
    public List<ReactionDto> Reactions { get; set; } = new();
    public List<CommentDto> Replies { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class ReactionDto
{
    public string Emoji { get; set; } = string.Empty;
    public int Count { get; set; }
    public bool DidIReact { get; set; }
}

public class CreateCommentRequest
{
    public string Url { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    /// <summary>Dolu ise bu yorum bir cevaptır (threaded comment).</summary>
    public Guid? ParentCommentId { get; set; }
}

public class DiscoverDto
{
    public string Url { get; set; } = string.Empty;
    public int CommentCount { get; set; }
    public int TotalUpvotes { get; set; }
}

public class VoteRequest
{
    public string Emoji { get; set; } = string.Empty;
}

public class ReportRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
