---
paths:
  - "**/*.cs"
---

# Clean Code Rules (C#)

## Naming
- PascalCase: classes, methods, properties. `_camelCase`: private fields. camelCase: locals, parameters.
- Clear, full names with no abbreviations or typos (`CategoryRepository`, not `CateroryRepository`).
- Async methods end with `Async`; interfaces start with `I`; booleans read as questions (`isValid`, `hasItems`).

## Methods & classes
- One responsibility per method and per class. Keep methods short.
- Return early (guard clauses) instead of deep nesting.
- At most 3–4 parameters; if more are needed, pass an object or DTO.
- No magic numbers or strings: use config (`appsettings.json`) or `const`.

## SOLID
- **S**: each class has one reason to change (controller = HTTP, service = logic, repository = data).
- **O**: extend through new classes or interfaces, not by editing working code with `if/switch` chains.
- **L**: an implementation must fully honor its interface.
- **I**: small, focused interfaces; one per service and per repository.
- **D**: depend on interfaces, inject through the constructor, never `new` a service.

## No duplication (DRY)
- Shared logic lives in one place (e.g. the password-strength check belongs in one service and is reused).

## Layers
- Follow the layers in CLAUDE.md: controllers only map DTOs and return status codes; logic goes in Service; data access goes in Repositories.

## Fields & DI
- Dependencies go into `private readonly` fields through the constructor.
- Inject only what is actually used.

## Nullability & immutability
- Return types tell the truth: `Task<User?>` if the method can return null.
- Don't use `!` to silence nullable warnings.
- Prefer immutable types: `record` for DTOs, `readonly` fields.

## Logging
- Use structured templates, not `$"..."`:
  ```csharp
  _logger.LogInformation("User {UserId} updated", id);   // good
  _logger.LogInformation($"User {id} updated");          // bad
  ```
- Never log passwords or other sensitive data.

## Errors
- Before throwing an exception, look at the existing code and check whether it is needed. The project handles failures by returning `null` → `NotFound()`/`BadRequest()`, and there is no exception middleware yet. Throw only for truly unexpected states, not for normal flow.
- Every error response explains the problem:
  ```csharp
  return NotFound($"User {id} was not found");          // good
  return NotFound();                                     // bad
  ```
- No empty `catch`. Log the exception, then rethrow or return an explained error.
- Status codes follow the table in CLAUDE.md.

## Async
- Async all the way. Never `.Result` or `.Wait()`.

## Comments
- Comments explain *why*, not *what*. No comments that repeat the code.
- No leftover template comments (`// GET api/<UsersController>/5`), no commented-out code.

## Formatting & tidy files
- Consistent braces and indentation; one type per file.
- `var` only when the type is obvious from the right-hand side.
- Remove unused `using`s and dead code.

## Security
- No hard-coded secrets or connection strings. Use configuration.
