using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationQueue.Domain.Entities;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationQueue.Infrastructure.Messaging;

public sealed class NotificationConsumerService : BackgroundService
{
    private const string QueueName = "notifications";

    private readonly ILogger<NotificationConsumerService> _logger;
    private readonly string _hostName;
    private IConnection? _connection;
    private IModel? _channel;

    public NotificationConsumerService(ILogger<NotificationConsumerService> logger, string hostName)
    {
        _logger = logger;
        _hostName = hostName;
    }

    public override Task StartAsync(CancellationToken ct)
    {
        var factory = new ConnectionFactory { HostName = _hostName };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);
        return base.StartAsync(ct);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel!);

        consumer.Received += (_, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var notification = JsonSerializer.Deserialize<Notification>(json);

                _logger.LogInformation(
                    "[Consumer] Received {Type} → {Recipient}: {Title}",
                    notification?.Type, notification?.Recipient, notification?.Title);

                Thread.Sleep(200);

                _channel!.BasicAck(ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing notification");
                _channel!.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
            }
        };

        _channel!.BasicConsume(QueueName, autoAck: false, consumer: consumer);

        stoppingToken.WaitHandle.WaitOne();
        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
