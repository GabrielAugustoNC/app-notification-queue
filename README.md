# notification-queue

> Event-driven notification system with producer API, background consumer and React UI.

Demonstrates the producer/consumer pattern using RabbitMQ as the message broker. A .NET Minimal API accepts notification events and publishes them to a durable queue. A background service running in the same process consumes those messages and simulates dispatch by logging them. The React frontend lets you publish events and inspect what was sent in the current session.

---

## Why this stack

| Concern | Choice | Reason |
|---|---|---|
| API / Producer | .NET 9 Minimal API | Thin setup, easy DI, async-first |
| Consumer | .NET `BackgroundService` | Runs alongside the API in the same process; easy to extract to a separate service |
| Message broker | RabbitMQ 3 | Industry-standard AMQP broker; durable queues survive restarts |
| Frontend | React 18 + TypeScript + Vite | Type-safe, minimal dependencies |
| Container | Docker Compose | Starts RabbitMQ, API and frontend with one command |

---

## How it works

```
React UI
  │
  └── POST /notifications
         │
    .NET Minimal API (Producer)
         │
         └── INotificationPublisher.PublishAsync()
                  │
             RabbitMQ queue: "notifications"  (durable, persistent messages)
                  │
         BackgroundService (Consumer)
                  │
                  └── deserialize → log → BasicAck
```

The queue is declared as `durable: true` and messages are published with `Persistent: true`, so they survive a RabbitMQ restart. The consumer uses `BasicQos(prefetchCount: 1)` to process one message at a time and acknowledges only after successful processing. Failed messages are nack'd without requeue.

---

## Project structure

```
notification-queue/
├── backend/
│   ├── NotificationQueue.Domain/
│   │   ├── Entities/Notification.cs         # notification model
│   │   └── Interfaces/INotificationPublisher.cs
│   ├── NotificationQueue.Infrastructure/
│   │   └── Messaging/
│   │       ├── RabbitMqPublisher.cs          # AMQP publisher
│   │       └── NotificationConsumerService.cs  # BackgroundService consumer
│   └── NotificationQueue.API/
│       └── Program.cs                        # DI, CORS, POST /notifications endpoint
├── frontend/
│   └── src/
│       ├── App.tsx      # publish form + session history
│       ├── api.ts       # fetch wrapper
│       └── types.ts     # shared TypeScript types
└── docker-compose.yml
```

---

## Running locally

**Requirements:** Docker and Docker Compose.

```bash
git clone https://github.com/GabrielAugustoNC/notification-queue.git
cd notification-queue
docker compose up --build
```

| Service | URL |
|---|---|
| Frontend | http://localhost:5173 |
| API | http://localhost:5000 |
| RabbitMQ management UI | http://localhost:15672 — `guest` / `guest` |

**Without Docker** (requires RabbitMQ running locally or via Docker):

```bash
# Start only RabbitMQ
docker compose up rabbitmq -d

# Backend
cd backend
dotnet run --project NotificationQueue.API

# Frontend (separate terminal)
cd frontend
npm install
npm run dev
```

---

## API reference

### POST /notifications

Publishes a notification event to the queue.

```json
{
  "type": "order.created",
  "title": "Order #1234 confirmed",
  "body": "Your order is being processed.",
  "recipient": "user@example.com"
}
```

Accepted event types: `order.created` · `payment.approved` · `alert`

**Response `202 Accepted`:**

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "type": "order.created",
  "title": "Order #1234 confirmed",
  "body": "Your order is being processed.",
  "recipient": "user@example.com",
  "createdAt": "2025-01-15T10:00:00Z"
}
```

---

## Scaling out

To scale the consumer independently, move `NotificationConsumerService` to a separate Worker Service project:

```bash
dotnet new worker -n NotificationQueue.Worker
```

Point it at the same RabbitMQ instance. Multiple consumer instances will compete for messages automatically — RabbitMQ distributes them in round-robin.
