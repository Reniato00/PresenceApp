using Microsoft.AspNetCore.SignalR;
using OnlinePresenceApp.Services;

namespace OnlinePresenceApp.Hubs;

public class PresenceHub : Hub
{
    private readonly IPresenceTracker tracker;

    public PresenceHub(IPresenceTracker tracker)
    {
        this.tracker = tracker;
    }

    public override async Task OnConnectedAsync()
    {
        var username = Context.User?.Identity?.Name ?? Context.ConnectionId;

        await tracker.UserConnected(username, Context.ConnectionId);
        await Clients.All.SendAsync("UserIsOnline", username);

        var usersOnline = await tracker.GetOnlineUsers();
        await Clients.Caller.SendAsync("GetOnlineUsers", usersOnline);
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var username = Context.User?.Identity?.Name ?? Context.ConnectionId;

        var isOffline = await tracker.UserDisconnected(username, Context.ConnectionId);

        if (isOffline)
            await Clients.All.SendAsync("UserIsOffline", username);

        await base.OnDisconnectedAsync(exception);
    }
}
