using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace STM.Api.Notifications;

public interface IWebSocketConnectionRegistry
{
    Task AddAsync(string id, WebSocket socket, string userId, IEnumerable<string> roles);
    Task RemoveAsync(string id);
    Task BroadcastAllAsync(object payload, CancellationToken ct = default);
    Task BroadcastRoleAsync(string role, object payload, CancellationToken ct = default);
    Task SendToUserAsync(string userId, object payload, CancellationToken ct = default);
}

public sealed class WebSocketConnectionRegistry : IWebSocketConnectionRegistry
{
    private readonly ConcurrentDictionary<string, WebSocket> _sockets = new();
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _byUser = new();
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _byRole = new();

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public Task AddAsync(string id, WebSocket socket, string userId, IEnumerable<string> roles)
    {
        _sockets[id] = socket;

        if (!string.IsNullOrWhiteSpace(userId))
            _byUser.GetOrAdd(userId, _ => new())[id] = 1;

        foreach (var r in roles ?? Enumerable.Empty<string>())
        {
            if (string.IsNullOrWhiteSpace(r)) continue;
            var key = r.ToLowerInvariant();
            _byRole.GetOrAdd(key, _ => new())[id] = 1;
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string id)
    {
        _sockets.TryRemove(id, out _);
        foreach (var b in _byUser.Values) b.TryRemove(id, out _);
        foreach (var b in _byRole.Values) b.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    public Task BroadcastAllAsync(object payload, CancellationToken ct = default)
        => SendManyAsync(_sockets.Keys, payload, ct);

    public Task BroadcastRoleAsync(string role, object payload, CancellationToken ct = default)
    {
        if (!_byRole.TryGetValue(role.ToLowerInvariant(), out var conns)) return Task.CompletedTask;
        return SendManyAsync(conns.Keys, payload, ct);
    }

    public Task SendToUserAsync(string userId, object payload, CancellationToken ct = default)
    {
        if (!_byUser.TryGetValue(userId, out var conns)) return Task.CompletedTask;
        return SendManyAsync(conns.Keys, payload, ct);
    }

    private async Task SendManyAsync(IEnumerable<string> ids, object payload, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(payload, JsonOpts);
        var seg = new ArraySegment<byte>(Encoding.UTF8.GetBytes(json));

        foreach (var id in ids.ToArray())
            if (_sockets.TryGetValue(id, out var ws))
                await SafeSend(ws, seg, ct);
    }

    private static async Task SafeSend(WebSocket ws, ArraySegment<byte> seg, CancellationToken ct)
    {
        if (ws.State == WebSocketState.Open)
        {
            try { await ws.SendAsync(seg, WebSocketMessageType.Text, endOfMessage: true, ct); }
            catch { }
        }
    }
}
