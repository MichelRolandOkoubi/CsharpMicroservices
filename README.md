# Project 2: Microservices Solution

A distributed system demonstrating event-driven architecture and asynchronous inter-service communication.

## 🚀 Key Expertise Demonstrated
- **Microservices Architecture**: Separation of concerns between `UserService` and `PaymentService`.
- **Messaging Patterns**: Implementation of the **Pub/Sub** pattern using **MassTransit** and **RabbitMQ**.
- **Event-Driven Workflows**: Automatic wallet initialization in the Payment service triggered by a "UserCreated" event.
- **Shared Contracts**: Use of a shared library to maintain type safety across distributed boundary.

## 🛠 Tech Stack
- **Messaging**: MassTransit, RabbitMQ.
- **Core**: .NET 8.0 APIs.
- **Persistence**: SQLite (per service).
- **Orchestration**: Docker Compose.

## ⚙️ Setup & Deployment
1. **RabbitMQ**: Start the messaging broker.
   ```bash
   docker-compose up -d
   ```
2. **Database**: Run migrations for both services.
   ```bash
   # User Service
   dotnet ef database update --project UserService
   
   # Payment Service
   dotnet ef database update --project PaymentService
   ```
3. **Run Services**: Start both projects simultaneously.

## 🏗 Flow Description
1. Create a user via `UserService` POST endpoint.
2. An event `UserCreated` is published to RabbitMQ.
3. `PaymentService` consumes the event and creates an initial wallet for the new user.

---
*Part of the C# Expertise Roadmap.*
