using NotificationQueue.Domain.Entities;

namespace NotificationQueue.Domain.Interfaces;

public interface INotificationPublisher
{
    Task PublishAsync(Notification notification, CancellationToken ct = default);
}
