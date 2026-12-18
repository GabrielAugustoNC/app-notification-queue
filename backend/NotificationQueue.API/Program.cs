using NotificationQueue.Domain.Entities;
using NotificationQueue.Domain.Interfaces;
using NotificationQueue.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";

builder.Services.AddSingleton<INotificationPublisher>(_ => new RabbitMqPublisher(rabbitHost));

builder.Services.AddHostedService(sp =>
    new NotificationConsumerService(
        sp.GetRequiredService<ILogger<NotificationConsumerService>>(),
        rabbitHost));

builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p =>
        p.WithOrigins("http://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod()));

var app = builder.Build();

app.UseCors();

app.MapPost("/notifications", async (NotificationRequest req, INotificationPublisher publisher) =>
{
    if (string.IsNullOrWhiteSpace(req.Type) ||
        string.IsNullOrWhiteSpace(req.Title) ||
        string.IsNullOrWhiteSpace(req.Recipient))
        return Results.BadRequest("type, title and recipient are required.");

    var notification = new Notification
    {
        Type      = req.Type,
        Title     = req.Title,
        Body      = req.Body ?? string.Empty,
        Recipient = req.Recipient,
    };

    await publisher.PublishAsync(notification);
    return Results.Accepted($"/notifications/{notification.Id}", notification);
});

app.Run();

record NotificationRequest(string Type, string Title, string? Body, string Recipient);
