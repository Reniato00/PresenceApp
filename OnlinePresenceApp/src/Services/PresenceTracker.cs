using System.Collections.Concurrent;

namespace OnlinePresenceApp.Services;

public interface IPresenceTracker
{
    public Task<bool> UserConnected(string username, string connectionId);
    public Task<bool> UserDisconnected(string username, string connectionId);
    public Task<string[]> GetOnlineUsers();
}

public class PresenceTracker : IPresenceTracker
{
    private static readonly ConcurrentDictionary<string, HashSet<string>> OnlineUsers = new();

    public Task<bool> UserConnected(string username, string connectionId)
    {
        var isOnline = false;

        OnlineUsers.AddOrUpdate(username,
            _ => { isOnline = true; return new HashSet<string> { connectionId }; },
            (_, connections) =>
            {
                connections.Add(connectionId);
                return connections;
            });

        return Task.FromResult(isOnline);
    }

    public Task<bool> UserDisconnected(string username, string connectionId)
    {
        bool isOffline = false;

        if (!OnlineUsers.ContainsKey(username))
            return Task.FromResult(isOffline);

        OnlineUsers[username].Remove(connectionId);

        if (OnlineUsers[username].Count == 0)
        {
            OnlineUsers.TryRemove(username, out _);
            isOffline = true;
        }

        return Task.FromResult(isOffline);
    }

    public Task<string[]> GetOnlineUsers()
    {
        var users = OnlineUsers.Keys.OrderBy(x => x).ToArray();
        return Task.FromResult(users);
    }
}
