using System.Text;
using System.Text.Json;
using NotificationQueue.Domain.Entities;
using NotificationQueue.Domain.Interfaces;
using RabbitMQ.Client;

namespace NotificationQueue.Infrastructure.Messaging;

public sealed class RabbitMqPublisher : INotificationPublisher, IDisposable
{
    private const string QueueName = "notifications";

    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(string hostName)
    {
        var factory = new ConnectionFactory { HostName = hostName };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
    }

    public Task PublishAsync(Notification notification, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(notification);
        var body = Encoding.UTF8.GetBytes(json);

        var props = _channel.CreateBasicProperties();
        props.Persistent = true;

        _channel.BasicPublish(exchange: string.Empty, routingKey: QueueName,
                              basicProperties: props, body: body);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }
}
