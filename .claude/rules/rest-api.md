---
paths:
  - "WebAPI/Controllers/**/*.cs"
  - "DTOs/**/*.cs"
  - "WebAPI/WebAPI.http"
---

# REST API Rules

## Routes
- Every controller has `[ApiController]` and `[Route("api/[controller]")]`.
- Resources are plural nouns: `api/Users`, `api/Products`, `api/Orders`.
- A single item puts its id in the path, with a type constraint: `[HttpGet("{id:int}")]`.
- No verbs in routes; the HTTP method is the verb:
  ```
  GET  api/Users/5          // good
  GET  api/Users/GetUser/5  // bad
  ```
- An action that is not plain CRUD gets a sub-route: `POST api/Users/login`.
- Filtering, sorting and paging go in the query string, not the path:
  ```
  GET api/Products?name=chair&minPrice=10&skip=20      // good
  GET api/Products/chair/10/20                         // bad
  ```

## HTTP verbs
- **GET** only reads. No side effects, no writes.
- **POST** creates a new resource (or runs a sub-route action such as `login`).
- **PUT** replaces a whole resource by id: `PUT api/Users/{id}`.
- **DELETE** removes a resource by id: `DELETE api/Users/{id}`.
- GET, PUT and DELETE are idempotent: sending the same request twice leaves the same state.

## Status codes
Follow the table in CLAUDE.md. In short:
- **200 OK**: success with data, or a confirmed update.
- **201 Created**: after POST that creates, always through `CreatedAtAction`:
  ```csharp
  return CreatedAtAction(nameof(Get), new { id = userDTO.Id }, userDTO);   // good
  return Ok(userDTO);                                                       // bad for a create
  ```
- **400 Bad Request**: invalid input, with a message that explains it. DTO validation errors are returned automatically by `[ApiController]`; don't re-check them by hand.
- **404 Not Found**: the resource does not exist, with a message:
  ```csharp
  return NotFound($"Product {id} was not found");   // good
  return NotFound();                                 // bad
  ```
- Don't return 200 with an error inside the body, and don't return 500 on purpose for client mistakes.
- When adding an endpoint, add it to the status-code table in CLAUDE.md.

## Bodies & DTOs
- Request and response bodies are JSON DTO `record`s, split into `XxxRequestDTO` / `XxxResponseDTO` when they differ.
- Never receive or return an entity:
  ```csharp
  public async Task<ActionResult<UserResponseDTO>> Put(...)   // good
  public async Task<ActionResult<User?>> Put(...)             // bad: exposes the entity
  ```
- Map DTO ⇄ entity only with `IMapper`; every map lives in `WebAPI/AutoMapping.cs`.
- `[FromBody]` for the request body; `[FromQuery]` for filters and paging.
- Validation lives on the DTO with data annotations (`[Required]`, `[EmailAddress]`, `[Range]`, ...).

## Action signatures
- `public async Task<ActionResult<TDto>> ...` — async, returning a DTO type.
- Name actions by the verb (`Get`, `Post`, `Put`, `Delete`) or by the sub-action (`Login`). Don't give two actions the same name when they do different things:
  ```csharp
  [HttpPost("login")] public async Task<ActionResult<UserResponseDTO>> Login(...)   // good
  [HttpPost("login")] public async Task<ActionResult<UserResponseDTO>> Post(...)    // bad
  ```
- Controllers only map DTOs and return status codes; logic goes in the service (see CLAUDE.md layers).

## Stateless & secure
- The API is stateless: no server session; each request carries everything it needs.
- Never return passwords or other sensitive fields in a response DTO.
- Never put sensitive data in the URL (passwords, tokens). Send it in the body.

## Checklist for a new endpoint
1. Plural resource route, correct verb, id in the path, filters in the query string.
2. Request/response DTOs with validation, mapped in `AutoMapping.cs`.
3. Correct status codes with explaining messages; `CreatedAtAction` for creates.
4. A sample request added to `WebAPI/WebAPI.http`.
5. The CLAUDE.md status-code table updated.
