using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using STM.Api.Notifications;
using STM.Application.Common.Repositories;
using STM.Application.Mappings;
using System.Text;
using System.Text.Json;
using STM.Application.Services;

public sealed class NotificationConsumer : BackgroundService
{
    private readonly ILogger<NotificationConsumer> _logger;
    private readonly IServiceScopeFactory _sf;
    private readonly IConfiguration _cfg;

    private IConnection? _conn;
    private IModel? _ch;

    private const string QueueName = "stm.notifications.queue";

    public NotificationConsumer(
        ILogger<NotificationConsumer> logger,
        IServiceScopeFactory sf,
        IConfiguration cfg)
    {
        _logger = logger;
        _sf = sf;
        _cfg = cfg;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _cfg["RabbitMQ:Host"] ?? "localhost";
        var portStr = _cfg["RabbitMQ:Port"] ?? "5672";
        var user = _cfg["RabbitMQ:User"] ?? "guest";
        var password = _cfg["RabbitMQ:Password"] ?? "guest";
        _ = int.TryParse(portStr, out var port); if (port == 0) port = 5672;

        var factory = new ConnectionFactory
        {
            HostName = host,
            Port = port,
            UserName = user,
            Password = password,
            DispatchConsumersAsync = true 
        };

        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();

        _ch.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        _ch.BasicQos(0, 10, false);

        var consumer = new AsyncEventingBasicConsumer(_ch);
        consumer.Received += OnReceivedAsync;
        _ch.BasicConsume(QueueName, autoAck: false, consumer);

        _logger.LogInformation("NotificationConsumer started. Host={Host} Port={Port} User={User}", host, port, user);
        return Task.CompletedTask;
    }

    private async Task OnReceivedAsync(object sender, BasicDeliverEventArgs ea)
    {
        using var scope = _sf.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<INotificationRepository>();
        var pusher = scope.ServiceProvider.GetRequiredService<INotificationPusher>();

        try
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var msg = JsonSerializer.Deserialize<Msg>(json)!;

            var got = await repo.GetByIdAsync(msg.notificationId);
            if (got.IsError || got.Value is null)
            {
                _ch!.BasicAck(ea.DeliveryTag, multiple: false);
                return;
            }

            var n = got.Value;

            if (!string.IsNullOrWhiteSpace(n.TargetUserId))
            {
                await repo.BroadcastToUserAsync(n.Id, n.TargetUserId!);
                await pusher.PushUserAsync(n.TargetUserId!, n.ToBroadcastPayload());
            }
            else
            {
                await repo.BroadcastToCustomersAsync(n.Id, NotificationService.CustomerRoleId);
                await pusher.PushRoleAsync("Customer", n.ToBroadcastPayload());
            }

            await repo.MarkSentAsync(n.Id, n.CreatedBy.ToString()); 

            _ch!.BasicAck(ea.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Consume failed");
            _ch!.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
        }
    }

    public override void Dispose()
    {
        _ch?.Dispose();
        _conn?.Dispose();
        base.Dispose();
    }

    private sealed record Msg(Guid notificationId, string createdBy, string? targetUserId);
}
