# 🐇 Notification Queue

> Event-driven notification system with producer API and background consumer — built with **.NET 9**, **RabbitMQ** and **React**, with the support of **Claude AI (Anthropic)**.

---

## About

**Notification Queue** was built to explore the producer/consumer pattern with RabbitMQ in a .NET context. The idea was simple: a REST API accepts notification events and publishes them to a durable queue; a background service consumes those messages asynchronously and simulates dispatch.

The focus was on getting the fundamentals right — durable queues, persistent messages, manual acknowledgement and graceful shutdown — rather than building a production-grade notification service.

---

## Tech Stack

| Layer | Stack |
|---|---|
| Frontend | React 18 · TypeScript · Vite |
| API / Producer | .NET 9 · Minimal API |
| Consumer | .NET `BackgroundService` · RabbitMQ.Client |
| Message Broker | RabbitMQ 3 · AMQP |
| Container | Docker Compose |

---

## Features

- 📤 Publish notification events via REST API
- 🔄 Background consumer processes messages asynchronously
- 📋 Session history of published notifications in the UI
- 🐇 RabbitMQ management UI included (`guest/guest`)
- ✅ Manual ACK/NACK — failed messages are not requeued
- 💾 Durable queue + persistent messages survive broker restarts

---

## Architecture

```
React UI
  └── POST /notifications
         │
    .NET Minimal API (Producer)
         └── INotificationPublisher.PublishAsync()
                  │
             RabbitMQ — queue: "notifications"
             (durable: true · persistent: true · prefetchCount: 1)
                  │
         .NET BackgroundService (Consumer)
                  └── deserialize → log → BasicAck
```

The queue is declared `durable` and messages are published with `Persistent: true`, so they survive a RabbitMQ restart. The consumer uses `BasicQos(prefetchCount: 1)` to process one message at a time, acknowledging only after successful processing. Failed messages are nack'd without requeue.

---

## Built with AI Support

This project was built with **Claude Code** by [Anthropic](https://anthropic.com) as a study object. Claude acted as:

- 🏗️ **Architect** — defining the domain/infrastructure/API layer split and DI composition
- ⚡ **Pair programmer** — generating publisher, consumer, hosted service and React UI
- 🐛 **Debugger** — diagnosing RabbitMQ connection lifecycle and BackgroundService shutdown issues

---

## Getting Started

```bash
# Start everything
docker compose up --build
```

| Service | URL |
|---|---|
| Frontend | http://localhost:5173 |
| API | http://localhost:5000 |
| RabbitMQ UI | http://localhost:15672 · `guest` / `guest` |

**Without Docker** (requires RabbitMQ running):

```bash
# Start only RabbitMQ
docker compose up rabbitmq -d

# Backend
cd backend && dotnet run --project NotificationQueue.API

# Frontend
cd frontend && npm install && npm run dev
```

---

## Project Structure

```
notification-queue/
├── backend/
│   ├── NotificationQueue.Domain/
│   │   ├── Entities/Notification.cs
│   │   └── Interfaces/INotificationPublisher.cs
│   ├── NotificationQueue.Infrastructure/
│   │   └── Messaging/
│   │       ├── RabbitMqPublisher.cs
│   │       └── NotificationConsumerService.cs
│   └── NotificationQueue.API/
│       └── Program.cs
└── frontend/
    └── src/
        ├── App.tsx      # publish form + session history
        ├── api.ts       # fetch wrapper
        └── types.ts     # shared TypeScript types
```

---

## API Reference

```bash
POST /notifications
Content-Type: application/json

{
  "type": "order.created",
  "title": "Order #1234 confirmed",
  "body": "Your order is being processed.",
  "recipient": "user@example.com"
}
```

Accepted types: `order.created` · `payment.approved` · `alert`

**Response `202 Accepted`** — the event was published to the queue.

> To scale the consumer independently, move `NotificationConsumerService` to a separate `dotnet new worker` project pointing at the same RabbitMQ instance. Multiple instances will compete for messages automatically.
