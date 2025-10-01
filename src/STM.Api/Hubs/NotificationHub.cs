using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace STM.Api.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{userId}");

        var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value
               ?? Context.User?.FindFirst("role")?.Value
               ?? Context.User?.FindFirst("roles")?.Value;

        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
            await Groups.AddToGroupAsync(Context.ConnectionId, "role:customer");

        await base.OnConnectedAsync();
    }


    public override async Task OnDisconnectedAsync(Exception? ex)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(userId))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user:{userId}");

        var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value
               ?? Context.User?.FindFirst("role")?.Value
               ?? Context.User?.FindFirst("roles")?.Value;

        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "role:customer");

        await base.OnDisconnectedAsync(ex);
    }
}
