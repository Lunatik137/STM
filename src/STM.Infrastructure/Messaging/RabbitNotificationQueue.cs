using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using STM.Application.Common.Repositories;
using System.Text;
using System.Text.Json;

public sealed class RabbitNotificationQueue : INotificationQueue, IDisposable
{
    private readonly IConnection _conn;
    private readonly IModel _ch;

    private const string EX = "stm.notifications.exchange";
    private const string Q = "stm.notifications.queue";
    private const string RK = "notifications.send";

    public RabbitNotificationQueue(IConfiguration cfg)
    {
        var host = cfg["RabbitMQ:Host"] ?? "localhost";
        var portStr = cfg["RabbitMQ:Port"] ?? "5672";
        var user = cfg["RabbitMQ:User"] ?? "guest";
        var password = cfg["RabbitMQ:Password"] ?? "guest";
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

        var args = new Dictionary<string, object> { ["x-delayed-type"] = "direct" };
        _ch.ExchangeDeclare(EX, type: "x-delayed-message", durable: true, autoDelete: false, arguments: args);
        _ch.QueueDeclare(Q, durable: true, exclusive: false, autoDelete: false, arguments: null);
        _ch.QueueBind(Q, EX, RK);
    }

    public Task PublishAsync(Guid notificationId, DateTime? scheduledAtUtc, string createdBy, string? targetUserId)
    {
        var delayMs = 0;
        if (scheduledAtUtc is DateTime t)
            delayMs = (int)Math.Max(0, (t - DateTime.UtcNow).TotalMilliseconds);

        var payload = new { notificationId, createdBy, targetUserId };
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        var props = _ch.CreateBasicProperties();
        props.DeliveryMode = 2; 
        props.ContentType = "application/json";
        props.MessageId = Guid.NewGuid().ToString("N");
        props.Headers = new Dictionary<string, object> { ["x-delay"] = delayMs };

        _ch.BasicPublish(exchange: EX, routingKey: RK, basicProperties: props, body: body);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _ch?.Dispose();
        _conn?.Dispose();
    }
}
