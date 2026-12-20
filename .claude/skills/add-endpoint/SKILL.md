---
name: add-endpoint
description: Add a REST endpoint (a GET/POST/PUT/DELETE function or action) to this Web API — on an existing controller or as a new resource. Use when the user asks to create, add or write an endpoint or a function for a resource. Plans first, implements after approval.
argument-hint: "<VERB> <route> <what it does>  e.g. DELETE api/Products/{id}"
---

# Add endpoint

Request: $ARGUMENTS (if empty, take it from the user's message)

## 1. Investigate (read only)
- If the verb, route, body or response is unclear, ask first.
- Read the controller, IXxxService/XxxService, IXxxRepository/XxxRepository,
  the DTO file, the entity in Entities/, WebAPI/AutoMapping.cs, WebAPI/Program.cs.
- Decide: existing resource (add methods) or new resource (all layers).

## If the table does not exist
Check Entities/ and Repositories/StoreDBContext.cs. If there is no entity/table:
1. Tell the user the table is missing.
2. Give a SQL Server CREATE TABLE script (do not run it): plural table name,
   `Id INT IDENTITY` primary key, NCHAR(n) text like the existing tables,
   foreign keys named FK_<Table>_<RefTable>.
3. Tell the user to run it on the database and regenerate the context and
   entities with EF Core Power Tools (Repositories/efpt.config.json; add the
   new table there). Never hand-edit StoreDBContext or entities.
4. Stop and wait. Continue with step 2 after the user says the table exists.

## 2. Show the plan and wait
List: verb + route, request/response DTOs, status codes (200/201/400/404 per the
CLAUDE.md table), and every file to change. Write no code until the user approves.

## 3. Implement, in layer order
1. Repository + interface: async, name ends in Async, returns null when not found.
2. Service + interface: business logic; ILogger<T> with structured templates
   ("Order {OrderId} created", id), never $"..."; never log sensitive data.
3. DTOs: record types, XxxRequestDTO / XxxResponseDTO, data-annotation
   validation; no passwords in responses.
4. WebAPI/AutoMapping.cs: add the maps (ForCtorParam for flattened fields).
5. WebAPI/Program.cs: AddTransient for a new repository and service (new resource only).
6. Controller: [ApiController], [Route("api/[controller]")], typed id route
   ("{id:int}"), async Task<ActionResult<TDto>>, map with IMapper only.
   - Create → CreatedAtAction(nameof(Get), new { id = dto.Id }, dto)
   - Not found → NotFound($"Product {id} was not found")
   - Invalid → BadRequest("explaining message")
   - Name the action by its verb or sub-action (Login), no template comments.

## 4. Docs
- Add a sample request to WebAPI/WebAPI.http.
- Add the endpoint to the status-code table in CLAUDE.md.

## 5. Verify
- dotnet build WebAPI.slnx must pass with no new warnings.
- Run the "Checklist for a new endpoint" in rest-api.md.
- Report the changed files; suggest testing in /swagger or WebAPI.http.

## Don't
- Return or receive entities; use StoreDBContext in a controller.
- Use .Result / .Wait().
- Change unrelated code, or commit.
