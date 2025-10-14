using System.Threading;
using System.Threading.Tasks;

namespace STM.Api.Notifications;

public interface INotificationPusher
{
    Task PushAllAsync(object payload, CancellationToken ct = default);
    Task PushRoleAsync(string role, object payload, CancellationToken ct = default);
    Task PushUserAsync(string userId, object payload, CancellationToken ct = default);
}

public sealed class WebSocketNotificationPusher(IWebSocketConnectionRegistry registry) : INotificationPusher
{
    public Task PushAllAsync(object payload, CancellationToken ct = default)
        => registry.BroadcastAllAsync(payload, ct);

    public Task PushRoleAsync(string role, object payload, CancellationToken ct = default)
        => registry.BroadcastRoleAsync(role, payload, ct);

    public Task PushUserAsync(string userId, object payload, CancellationToken ct = default)
        => registry.SendToUserAsync(userId, payload, ct);
}
