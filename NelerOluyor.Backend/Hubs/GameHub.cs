using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;

namespace NelerOluyor.Backend.Hubs;

public class GameHub : Hub
{
    // A sample method to receive emojis/events from clients
    public async Task SendEmoji(string emoji)
    {
        // Broadcast the emoji to all other connected clients
        await Clients.Others.SendAsync("ReceiveEmoji", Context.ConnectionId, emoji);
    }
}
