# skills-demo

Demo of .NET skills

## Prompt

Create an ASP.NET Core Web API (.NET 10) project for the product catalog of an online retailer.
Each product has a name, description, price, category (an enum: Electronics, Clothing,
Food, Books), an image, and available stock.

The API should support create, list, read, update, and delete of products.
The list method should support a filter on product category.

Use an in-memory service behind an interface for data storage.
Add OpenAPI documentation with rich metadata on each endpoint.

## Branch Comparison: `no-skill` vs `with-skill`

The `no-skill` branch contains a Web API built without the `dotnet-webapi` skill, while the `with-skill` branch was built with it active. Here are the key differences and how the SKILL.md influenced them:

| Area | `no-skill` branch | `with-skill` branch | SKILL.md rule |
|------|-------------------|---------------------|---------------|
| **API style** | Controllers (`ProductsController : ControllerBase`) | Minimal APIs (`ProductEndpoints` static class with `MapProducts` extension) | Step 1: default to minimal APIs for new projects; organize via `Map<Resource>` extension methods |
| **DTOs** | Exposes `Product` entity directly in requests/responses | Separate `CreateProductRequest`, `UpdateProductRequest`, `ProductResponse` as `sealed record` types | Step 2: never expose entities directly; use `sealed record`; naming convention `Create{Entity}Request` / `{Entity}Response` |
| **Validation** | None (controller model binding only) | Data annotations (`[Required]`, `[Range]`, `[MaxLength]`) + `builder.Services.AddValidation()` | Step 2: minimal APIs require explicit `AddValidation()` opt-in |
| **Return types** | `IActionResult` (`Ok()`, `NotFound()`) | `TypedResults` with explicit `Results<T1,T2>` return type annotations | Step 3: prefer `TypedResults`; annotate lambdas with `Results<Ok<T>, NotFound>` |
| **CancellationToken** | Not accepted by any endpoint | Every handler accepts and forwards `CancellationToken` | Step 3: accept `CancellationToken` in every endpoint signature |
| **Async** | Synchronous service calls | Fully async (`GetAllAsync`, `CreateAsync`, etc.) | Step 3: forward CancellationToken through all async calls |
| **POST response** | `CreatedAtAction(...)` | `TypedResults.Created($"/api/products/{id}", product)` with `Location` header | Step 3: POST 201 — use `TypedResults.Created(...)` for minimal APIs |
| **JSON serialization** | Default settings | `JsonStringEnumConverter`, strict number handling, case-sensitive properties, omit nulls | Step 2 & 4: enums as strings by default; strict JSON for new projects |
| **Error handling** | None (framework defaults) | `ApiExceptionHandler` implementing `IExceptionHandler` + `ProblemDetails` responses | Step 5 (middleware): centralized exception-to-ProblemDetails mapping |
| **OpenAPI metadata** | Inline `AddDocumentTransformer` with title/description | `.WithName()`, `.WithSummary()`, `.WithDescription()` chained on each endpoint | Step 4: add descriptive metadata per endpoint |
| **Model exposure** | `Product` class is `public` | `Product` class is `internal sealed` (hidden from API surface) | Step 2: never expose EF/domain entities directly |
| **XML doc comments** | On controller methods only | On all DTOs (`<summary>` tags) | Step 2: XML doc comments on all DTOs for OpenAPI spec enrichment |
| **.http test file** | Single boilerplate request to a non-existent `/weatherforecast/` endpoint | Comprehensive file exercising all CRUD operations plus error cases (404s, category filtering) | "When to Use": adding `.http` files or similar request-based API testing artifacts |

### Summary

The SKILL.md steered every structural decision: choosing minimal APIs over controllers, introducing a DTO layer with sealed records, adding typed results with proper `Results<>` annotations, wiring up validation explicitly, enforcing async + CancellationToken throughout, configuring strict JSON serialization with string enums, and adding centralized ProblemDetails error handling. The `no-skill` version is a straightforward controller-based API that exposes its domain model directly with no validation or error handling middleware.
