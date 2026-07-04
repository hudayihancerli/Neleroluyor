namespace NelerOluyor.Shared.DTOs;

public class CommentDto
{
    public Guid Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int Upvotes { get; set; }
    public int Downvotes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateCommentRequest
{
    public string Url { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class DiscoverDto
{
    public string Url { get; set; } = string.Empty;
    public int CommentCount { get; set; }
    public int TotalUpvotes { get; set; }
}
