using Microsoft.Extensions.DependencyInjection;
using Net.payOS;
using Scalar.AspNetCore;
using Serilog;
using STM.Api;
using STM.Api.Notifications;
using STM.Application;
using STM.Application.Common.Mappings;
using STM.Application.Contracts.Payment;
using STM.Application.Services;
using STM.Application.Services.PaymentService;
using STM.Infrastructure;
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();
try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddWebServices(builder.Configuration);

    builder.Services.AddNotificationWebSockets();

    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromDays(30);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

    builder.Services.AddAutoMapper(
     typeof(Program).Assembly,
     typeof(OrderMappingProfile).Assembly
    );

    builder.Services.AddHostedService<ZaloPaySyncService>();

    var app = builder.Build();

    app.UseExceptionHandler(_ => { });

    if (app.Environment.IsProduction())
    {
        app.UseHsts();
    }

    app.MapScalarApiReference(settings => { settings.OpenApiRoutePattern = "/api/specification.json"; });
    app.UseSwaggerUi(settings =>
    {
        settings.Path = "/api";
        settings.DocumentPath = "/api/specification.json";
        settings.DocExpansion = "list";
    });

    app.UseRouting();
    app.UseStaticFiles();
    app.UseCors();

    app.UseSerilogRequestLogging();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseWebSockets(new WebSocketOptions
    {
        KeepAliveInterval = TimeSpan.FromSeconds(30)
    });
    app.MapNotificationWebSocket();
    app.Map("/_ws-echo", async ctx =>
    {
        if (!ctx.WebSockets.IsWebSocketRequest)
        {
            ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
            await ctx.Response.WriteAsync("{\"error\":\"Expected a WebSocket request\"}");
            return;
        }

        using var ws = await ctx.WebSockets.AcceptWebSocketAsync();
        var buffer = new byte[4096];

        while (true)
        {
            var result = await ws.ReceiveAsync(buffer, ctx.RequestAborted);
            if (result.CloseStatus.HasValue)
            {
                await ws.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, ctx.RequestAborted);
                break;
            }
            await ws.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count),
                               result.MessageType, result.EndOfMessage, ctx.RequestAborted);
        }
    });

    app.Map("/", () => Results.Redirect("/api"));
    app.MapControllers();

    await app.RunAsync();

    Log.Information("Stopped Cleanly");
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "An unhandled exception occurred during bootstrapping");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program
{
}
