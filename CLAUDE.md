# CLAUDE.md

This file guides Claude Code when working in this repository.

## Overview

An ASP.NET Core Web API on .NET 10 for an online store (users, products, categories, orders). Data lives in SQL Server and is accessed through EF Core. A small static front end is served from `WebAPI/wwwroot`.

## Build & run

- Build: `dotnet build WebAPI.slnx`
- Run: `dotnet run --project WebAPI` (launch profiles are in `WebAPI/Properties/launchSettings.json`)
- Swagger UI (Development only): `/swagger`; OpenAPI document at `/openapi/v1.json`
- Manual requests: `WebAPI/WebAPI.http`
- Tests: see [Tests](#tests) below.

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

## Tests

`TestProject` (xUnit + Moq + Moq.EntityFrameworkCore) references every project.

### Running

- All tests: `dotnet test WebAPI.slnx`
- Unit tests only (no database needed): `dotnet test --filter "FullyQualifiedName~UnitTesting"`
- Integration tests only: `dotnet test --filter "FullyQualifiedName~IntegrationTests"`
- One class: `dotnet test --filter "FullyQualifiedName~UserRepositoryUnitTesting"`

Integration tests need the SQL Server named in `TestProject/appsettings.test.json` (`ConnectionStrings:TestDb`).

### Layout

- `UnitTests/Repositories`, `UnitTests/Services`, `UnitTests/Controllers`: one `XxxUnitTesting` class per class under test.
- `IntegrationTests/Repositories`: one `XxxIntegrationTests` class per repository. Integration tests for another project get their own folder next to it.
- `IntegrationTests/DatabaseFixture.cs`: shared test-database setup.

### Unit tests

- Each layer mocks only the layer below it: repositories mock `StoreDBContext` (`new Mock<StoreDBContext>(new DbContextOptions<StoreDBContext>())`, tables via `ReturnsDbSet`, `FindAsync` on a mocked `DbSet`); services mock `IXxxRepository`, `IStrongPassword`, `IConfiguration`, `ILogger<T>`; controllers mock `IXxxService` and `IMapper`.
- Build the mocks and the class under test in the test-class constructor (xUnit creates a new instance per test).

### Integration tests

- Each test class uses `IClassFixture<DatabaseFixture>`. The fixture creates its own `test_db_<guid>` database with `EnsureCreated` and deletes it in `Dispose`, so classes run in parallel. Tests never touch `StoreDB`.
- All tests in a class share one context and database: call `ChangeTracker.Clear()` in the constructor, seed through the context (not the method under test), and use unique data (Guid-based emails and category names).
- Call `ChangeTracker.Clear()` before reading back, so the read goes to SQL Server.
- String columns are `nchar`, so values come back padded with spaces: compare with `.Trim()`.

### Conventions

- Test names: `Method_Scenario_Expected`, with `// Arrange`, `// Act`, `// Assert` comments.
- Every method gets at least one happy and one unhappy test; use `[Theory]` + `[InlineData]` for the same test with different data.
- Tests that already pass are locked by the protect-tests hook (`.claude/hooks/protect-tests/`). Never edit, skip, move, delete or recreate them, not even through shell commands. When production code changes, run `dotnet test WebAPI.slnx`; if a locked test fails, fix the production code, or tell the user which test fails and why.
- A new test may be created and fixed until it passes. Then it is locked.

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
