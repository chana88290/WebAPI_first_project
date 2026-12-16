# CLAUDE.md

This file guides Claude Code when working in this repository.

## Overview

An ASP.NET Core Web API on .NET 10 for an online store (users, products, categories, orders). Data lives in SQL Server and is accessed through EF Core. A small static front end is served from `WebAPI/wwwroot`.

## Build & run

- Build: `dotnet build WebAPI.slnx`
- Run: `dotnet run --project WebAPI` (launch profiles are in `WebAPI/Properties/launchSettings.json`)
- Swagger UI (Development only): `/swagger`; OpenAPI document at `/openapi/v1.json`
- Manual requests: `WebAPI/WebAPI.http`
- There is no test project yet.

## Architecture & layers

Dependency chain: `WebAPI` → `Service` → `Repositories` → `Entities`. `WebAPI` also references `DTOs`.

- **WebAPI/Controllers**: `[ApiController]` with route `api/[controller]`. Controllers inject `IXxxService` and `IMapper`, map DTO ⇄ entity, and return `ActionResult<TDto>`.
- **Service**: `IXxxService` / `XxxService` hold the business logic. Logging goes through `ILogger<T>` (NLog, configured in `WebAPI/nlog.config`).
- **Repositories**: `IXxxRepository` / `XxxRepository` work over `StoreDBContext`. The context and entities are database-first, scaffolded with EF Core Power Tools (`Repositories/efpt.config.json`, fluent API only). When the schema changes, regenerate them rather than editing by hand.
- **Entities**: EF entity classes (`User`, `Product`, `Category`, `Order`, `OrderItem`, `Userlog`).
- **DTOs**: C# `record` types split into request and response (e.g. `UserRequestDTO` / `UserResponseDTO`), validated with data annotations.
- **AutoMapper**: every map is defined in `WebAPI/AutoMapping.cs`.
- **DI**: every repository and service is registered with `AddTransient` in `WebAPI/Program.cs`. The DbContext is Transient too.

### Conventions

- async/await end to end; async methods end with `Async`.
- One interface per service and per repository.
- Controllers never use `StoreDBContext` directly; they go through a service.
- Controllers expose DTOs, never entities.

### Adding a feature

Entity → Repository (+ interface) → Service (+ interface) → DTO → map in `AutoMapping.cs` → register in `Program.cs` → Controller.

## REST API conventions

- Resource-based routes: plural nouns under `api/[controller]` (`api/Users`, `api/Products`, ...), with the id in the path for a single item (`api/Users/{id}`).
- HTTP verbs by meaning: GET reads (no side effects), POST creates, PUT updates a whole resource by id, DELETE removes (if added).
- Filtering and paging go in the query string, not the path (e.g. `GET api/Products?name=&categoriesId=&minPrice=&maxPrice=&position=&skip=`).
- Request and response bodies are JSON DTOs; entities are never sent or received directly.
- Creating a resource returns 201 via `CreatedAtAction(nameof(Get), new { id }, dto)`, which sets the `Location` header.
- The API is stateless: each request carries everything it needs.
- An action that is not plain CRUD gets a sub-route (e.g. `POST api/Users/login`).

## Controller status codes

**200 OK**
The request succeeded and the response holds the requested data (or confirms the update).
- GET `api/Categories`
- GET `api/Orders/{id}`
- POST `api/Passwords`
- GET `api/Products`
- GET `api/Products/{id}`
- GET `api/Users/{id}`
- POST `api/Users/login`
- PUT `api/Users/{id}`

**201 Created**
A new resource was created; the body holds it and the `Location` header points to it.
- POST `api/Orders`
- POST `api/Users`

**400 Bad Request**
The client sent invalid data, so the server refused to process the request.
- POST `api/Orders`
- POST `api/Users`
- PUT `api/Users/{id}`
- Any endpoint whose DTO fails validation (returned automatically by `[ApiController]`)

**404 Not Found**
The requested resource does not exist.
- GET `api/Categories`
- GET `api/Orders/{id}`
- GET `api/Products`
- GET `api/Products/{id}`
- GET `api/Users/{id}`
- POST `api/Users/login`

New endpoints should follow the same pattern: 200/201 on success, 404 when nothing is found, 400 for invalid input.
