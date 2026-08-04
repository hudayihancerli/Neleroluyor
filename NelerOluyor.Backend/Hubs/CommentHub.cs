using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace NelerOluyor.Backend.Hubs;

/// <summary>
/// Yorum odası hub'ı. Her URL bir "oda" (group) olarak modellenir.
/// Kimlik doğrulanmamış kullanıcılar da okuyabilir (JoinRoom), 
/// sadece yorum atmak için auth gereklidir (API katmanında kontrol edilir).
/// </summary>
public class CommentHub(ILogger<CommentHub> logger) : Hub
{
    /// <summary>
    /// İstemci belirli bir URL'in "odasına" katılır.
    /// Hem anonim hem de kimlik doğrulanmış kullanıcılar katılabilir.
    /// </summary>
    public async Task JoinRoom(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        var groupName = GetGroupName(url);
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        logger.LogInformation(
            "Connection {ConnectionId} joined room '{GroupName}'",
            Context.ConnectionId, groupName);
    }

    /// <summary>
    /// İstemci bir URL odasından ayrılır.
    /// </summary>
    public async Task LeaveRoom(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        var groupName = GetGroupName(url);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        logger.LogInformation(
            "Connection {ConnectionId} left room '{GroupName}'",
            Context.ConnectionId, groupName);
    }

    /// <summary>
    /// Bağlantı kurulduğunda, kimlik doğrulanmış kullanıcı için
    /// kişisel bildirim grubuna eklenir.
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            // Kullanıcıya özel bildirim grubu: "user:{userId}"
            await Groups.AddToGroupAsync(Context.ConnectionId, GetUserGroupName(userId));
            logger.LogInformation(
                "Authenticated user {UserId} connected with ConnectionId {ConnectionId}",
                userId, Context.ConnectionId);
        }

        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Bağlantı kesildiğinde kullanıcı grubundan çıkarılır.
    /// SignalR URL gruplarını otomatik temizler, sadece user grubunu temizliyoruz.
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetUserGroupName(userId));
        }

        if (exception is not null)
        {
            logger.LogWarning(exception,
                "Connection {ConnectionId} disconnected with error",
                Context.ConnectionId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    // ── Yardımcı grup adı üreticileri ──────────────────────────────────────

    /// <summary>URL bazlı oda grup adı. Örn: "room:github.com/torvalds/linux"</summary>
    public static string GetGroupName(string url) => $"room:{url}";

    /// <summary>Kullanıcı bazlı bildirim grup adı. Örn: "user:3fa85f64-..."</summary>
    public static string GetUserGroupName(string userId) => $"user:{userId}";
}
