using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using STM.Application.Services;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace STM.Api.Notifications;

public static class WebSocketExtensions
{
    public static IServiceCollection AddWebSockets(this IServiceCollection services)
        => services
            .AddSingleton<IWebSocketConnectionRegistry, WebSocketConnectionRegistry>()
            .AddSingleton<IPusher, WebSocketPusher>();

    public static IEndpointRouteBuilder MapWebSocket(this IEndpointRouteBuilder app)
    {
        app.Map("/notifications", async context =>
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

            var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var c in context.User.FindAll(ClaimTypes.Role))
                roles.Add(c.Value);

            foreach (var c in context.User.FindAll("role"))
            {
                if (string.IsNullOrWhiteSpace(c.Value)) continue;
                if (c.Value.TrimStart().StartsWith("["))
                {
                    try
                    {
                        var arr = System.Text.Json.JsonSerializer.Deserialize<string[]>(c.Value);
                        if (arr != null) foreach (var v in arr) if (!string.IsNullOrWhiteSpace(v)) roles.Add(v);
                    }
                    catch { }
                }
                else
                {
                    roles.Add(c.Value);
                }
            }

            await registry.AddAsync(id,
                socket,
                context.User.FindFirst("nameid")?.Value ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "",
                roles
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

        //return app;

        app.Map("/chat", async context =>
        {
            // ✅ 1. Xác thực người dùng
            var authResult = await context.AuthenticateAsync();
            if (!authResult.Succeeded || !(context.User?.Identity?.IsAuthenticated ?? false))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized WebSocket connection.");
                return;
            }

            // ✅ 2. Lấy userId từ claim
            var userIdStr = context.User.FindFirst("nameid")?.Value ??
                            context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Invalid or missing user ID claim.");
                return;
            }

            // ✅ 3. Chuẩn bị WebSocket và registry
            var socket = await context.WebSockets.AcceptWebSocketAsync();
            var registry = context.RequestServices.GetRequiredService<IWebSocketConnectionRegistry>();
            var chatService = context.RequestServices.GetRequiredService<IChatService>();

            var connId = Guid.NewGuid().ToString("N");
            await registry.AddAsync(connId, socket, userIdStr, []); // registry dùng string userId

            var buffer = new byte[8 * 1024];

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    var result = await socket.ReceiveAsync(buffer, context.RequestAborted);
                    if (result.MessageType == WebSocketMessageType.Close)
                        break;

                    var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    ChatMessagePayload? msg = null;

                    try
                    {
                        msg = JsonSerializer.Deserialize<ChatMessagePayload>(json,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch (JsonException)
                    {
                        Console.WriteLine($"❌ Invalid JSON from user {userId}: {json}");
                        continue;
                    }

                    if (msg == null || msg.RoomId == Guid.Empty || msg.ReceiverId == Guid.Empty)
                        continue;

                    // ✅ 4. Lưu tin nhắn
                    var saveResult = await chatService.SaveMessageAsync(
                        msg.RoomId,
                        msg.ReceiverId,
                        msg.Content,
                        msg.FileUrl,
                        msg.FileType
                    );

                    if (saveResult.IsError)
                    {
                        Console.WriteLine($"❌ SaveMessageAsync failed: {saveResult.FirstError.Description}");
                        continue;
                    }

                    // ✅ 5. Push tin nhắn đến người nhận
                    var payload = new
                    {
                        type = "NewChatMessage",
                        roomId = msg.RoomId,
                        senderId = userId,
                        receiverId = msg.ReceiverId,
                        content = msg.Content,
                        fileUrl = msg.FileUrl,
                        fileType = msg.FileType,
                        sentAt = DateTime.UtcNow
                    };

                    await registry.SendToUserAsync(msg.ReceiverId.ToString(), payload);
                }
            }
            catch (OperationCanceledException)
            {
                // graceful stop
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 WebSocket chat error: {ex.Message}");
            }
            finally
            {
                await registry.RemoveAsync(connId);

                if (socket.State != WebSocketState.Closed)
                    await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", context.RequestAborted);
            }
        })
        .WithMetadata(new AuthorizeAttribute());

        return app;
    }
}
public class ChatMessagePayload
{
    public Guid RoomId { get; set; }
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public string Content { get; set; } = "";
    public string? FileUrl { get; set; } = "";
    public string? FileType { get; set; } = "";
    public string? RoomType { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
