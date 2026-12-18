namespace NotificationQueue.Domain.Entities;

public class Notification
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Type { get; init; } = string.Empty;   // order.created | payment.approved | alert
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
    public string Recipient { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
