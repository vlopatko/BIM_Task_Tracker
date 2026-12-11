# BIM Task Tracker

An ASP.NET Core API for coordinating tasks across engineering projects. The OpenAPI contract covers projects, task status, assignees, deadlines, comments, and attachment metadata.

**Current scope** — PostgreSQL persistence and request validation work. Controller actions are stubs that return `501 Not Implemented` for valid requests. Swagger documents the planned success responses and JWT authentication.

## Architecture

The API runs as one application with four Clean Architecture layers.

- **Domain** defines the entities and task statuses.
- **Application** defines service and repository interfaces, plus request and response models.
- **Infrastructure** implements the repositories with EF Core and manages PostgreSQL migrations and seed data.
- **Api** validates HTTP requests, publishes OpenAPI, and wires up dependencies in `Program.cs`.

A composite foreign key ensures that only project members can be assigned tasks. Tasks can also remain unassigned.

<details>
<summary>Database relationships</summary>

```mermaid
erDiagram
    projects ||--o{ project_members : includes
    users ||--o{ project_members : joins
    projects ||--o{ tasks : contains
    project_members o|--o{ tasks : handles
    users ||--o{ comments : writes
    tasks ||--o{ comments : has
    tasks ||--o{ attachments : has
```

</details>

## Run locally

With .NET 10 SDK and Docker Compose v2 installed, start Docker and run these commands from the repository root.

```sh
docker compose up -d --wait db
dotnet restore
dotnet tool restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api --no-launch-profile -- --urls http://127.0.0.1:5080
```

Open [Swagger UI](http://127.0.0.1:5080/swagger/index.html) or send the sample requests in [Tracker.http](Tracker.http).

## Tests

Run `dotnet test -c Release` to check layer dependencies, API contracts, and repository behavior. Testcontainers starts a temporary PostgreSQL instance for integration tests.
