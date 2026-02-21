using Microsoft.AspNetCore.SignalR;
using CodeCoffe.Application.Auth;

namespace CodeCoffe.Infrastructure.Realtime.Hubs;

// Requires authorization
// [Authorize]
public class ChatHub : Hub
{
    public async Task SendMessage(string channelId, string message)
    {
        var username = Context.User?.Identity?.Name ?? "Anonymous";
        
        // Broadcast to specific stream channel
        await Clients.Group(channelId).SendAsync("ReceiveMessage", username, message, DateTime.UtcNow);
    }

    public async Task JoinChannel(string channelId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, channelId);
        await Clients.Group(channelId).SendAsync("UserJoined", Context.User?.Identity?.Name ?? "Anonymous");
    }

    public async Task LeaveChannel(string channelId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, channelId);
    }
}
