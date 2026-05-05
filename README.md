# JobSystem

JobSystem is a .NET job control application. The API receives job requests, stores them in PostgreSQL, writes an outbox message in the same database transaction, and a worker publishes pending outbox messages to Google Pub/Sub.

The application focuses on reliable job registration and dispatch. PostgreSQL is the source of truth for created jobs, and the outbox pattern guarantees that each accepted job has a corresponding message to be published asynchronously.

## Architecture

- `JobSystem.Api`: HTTP API and dependency injection setup.
- `JobSystem.Application`: use cases, DTOs, repository contracts, and service contracts.
- `JobSystem.Domain`: core entities and enums.
- `JobSystem.Infrastructure`: Entity Framework Core, PostgreSQL repositories, unit of work, migrations, and Pub/Sub publisher.
- `JobSystem.Worker`: background worker that publishes outbox messages.

Application flow:

```text
POST /jobs
  -> JobService creates Job + OutboxMessage
  -> UnitOfWork saves both together
  -> OutboxPublisherWorker reads pending outbox messages
  -> Pub/Sub receives the job message
  -> outbox message is marked as processed
```

## Requirements

- .NET 10 SDK
- Docker

## Running Locally

Start the dependencies:

```powershell
docker compose up -d
```

Run the API:

```powershell
dotnet run --project src/JobSystem.Api/JobSystem.Api.csproj
```

Run the outbox worker:

```powershell
dotnet run --project src/JobSystem.Worker/JobSystem.Worker.csproj
```

Create a job:

```http
POST /jobs
Content-Type: application/json

{
  "type": "email",
  "payload": "{\"to\":\"user@example.com\"}"
}
```

## Tests

Run all tests:

```powershell
dotnet test JobSystem.slnx
```

## CI

GitHub Actions runs on pushes and pull requests to `main`:

- restore
- build
- test

The workflow is defined at `.github/workflows/ci.yml`.
