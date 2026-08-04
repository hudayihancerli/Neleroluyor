using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Features.Comments;

/// <summary>
/// Yorum işlemleri için iş mantığı arayüzü.
/// Endpoint'lerdeki doğrudan DbContext bağımlılığını kaldırarak SRP'ye uyum sağlar.
/// </summary>
public interface ICommentService
{
    /// <summary>Yeni yorum oluşturur. Mention tespiti ve bildirim oluşturma dahildir.</summary>
    /// <returns>Oluşturulan yorumun DTO'su ve mention bildirimleri</returns>
    Task<CreateCommentResult> CreateCommentAsync(CreateCommentRequest request, Guid userId, string username);

    /// <summary>URL'ye göre yorumları getirir (sayfalı, sıralı).</summary>
    Task<List<CommentDto>> GetCommentsAsync(string url, string? sort, int page, int pageSize, Guid? currentUserId);

    /// <summary>Bir yoruma reaction ekler/günceller/kaldırır (toggle).</summary>
    /// <returns>Güncellenmiş reaction listesi</returns>
    Task<VoteCommentResult> VoteCommentAsync(Guid commentId, string emoji, Guid userId);

    /// <summary>Kullanıcının kendi yorumunu siler.</summary>
    Task DeleteCommentAsync(Guid commentId, Guid userId);

    /// <summary>En popüler URL'leri keşfet formatında getirir.</summary>
    Task<List<DiscoverDto>> GetDiscoverAsync();

    /// <summary>Bir yorumu raporlar.</summary>
    Task ReportCommentAsync(Guid commentId, string reason, Guid userId);
}

/// <summary>CreateComment operasyonunun sonuç modeli.</summary>
public record CreateCommentResult(CommentDto Comment, string Url, List<NotificationDto> Notifications);

/// <summary>VoteComment operasyonunun sonuç modeli.</summary>
public record VoteCommentResult(Guid CommentId, string Url, List<ReactionDto> Reactions);
