using System.Net.WebSockets;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace STM.Api.Notifications;

public static class NotificationWebSocketExtensions
{
    public static IServiceCollection AddNotificationWebSockets(this IServiceCollection services)
        => services
            .AddSingleton<IWebSocketConnectionRegistry, WebSocketConnectionRegistry>()
            .AddSingleton<INotificationPusher, WebSocketNotificationPusher>();

    public static IEndpointRouteBuilder MapNotificationWebSocket(this IEndpointRouteBuilder app)
    {
        app.Map("/ws/notifications", async context =>
        {
            var authResult = await context.AuthenticateAsync();
            if (!authResult.Succeeded || !(context.User?.Identity?.IsAuthenticated ?? false))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Expected a WebSocket request.");
                return;
            }

            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            var registry = context.RequestServices.GetRequiredService<IWebSocketConnectionRegistry>();
            var id = Guid.NewGuid().ToString("N");

            await registry.AddAsync(id, socket,
                context.User.FindFirst("nameid")?.Value
                    ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                    ?? "",
                context.User.FindFirst("role")?.Value
                    ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
            );

            try
            {
                var buffer = new byte[8 * 1024];
                while (socket.State == WebSocketState.Open)
                {
                    var res = await socket.ReceiveAsync(buffer, context.RequestAborted);
                    if (res.MessageType == WebSocketMessageType.Close) break;
                }
            }
            finally
            {
                await registry.RemoveAsync(id);
                if (socket.State != WebSocketState.Closed)
                    await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", context.RequestAborted);
            }
        }).WithMetadata(new AuthorizeAttribute());

        return app;
    }
}
