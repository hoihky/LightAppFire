# Phase 2 — Application Pipeline

Phase 2 delivers a production-grade CQRS pipeline, HTTP error handling, request context, and full Catalog CRUD.

---

## Mediator Pipeline

Requests flow through open-generic middleware in registration order (outer → inner):

```
LoggingMiddleware
    → ValidationMiddleware (FluentValidation)
        → TransactionMiddleware (ITransactionalRequest only)
            → Handler
```

Register via `AddDefaultRequestMiddleware()` in module mediator setup.

---

## Validation

- FluentValidation validators live in `{Module}.Application/Validators/`.
- `ValidationMiddleware<,>` runs all `IValidator<TRequest>` implementations before the handler.
- Failures return `Result` / `Result<T>` when the response type supports it; otherwise `RequestValidationException` is thrown.
- HTTP mapping uses RFC 7807 problem details with an `errors` extension grouped by property name.

---

## Transactions

- Commands implement `ITransactionalRequest`.
- `TransactionMiddleware<,>` wraps the handler in `BeginTransaction` → `CommitTransaction` / `RollbackTransaction`.
- Handlers mutate repositories only; `CommitTransactionAsync` calls `SaveChangesAsync`.
- The in-memory unit of work demonstrates the pattern; EF Core (Phase 3) will provide real transactions.

---

## HTTP Layer

| Component | Role |
|-----------|------|
| `CorrelationIdMiddleware` | Reads or generates `X-Correlation-Id`; populates `IRequestContext` |
| `LightAppFireExceptionHandler` | Maps unhandled exceptions to problem details |
| `ProblemDetailsFactory` | Builds RFC 7807 payloads from `AppError` |
| `ResultHttpExtensions` | Maps `Result<T>` to HTTP status via `AppErrorKind` |
| `UseLightAppFire()` | Enables correlation + exception handling in the host pipeline |

### Status code mapping

| `AppErrorKind` | HTTP status |
|----------------|-------------|
| Validation | 400 |
| NotFound | 404 |
| Conflict | 409 |
| Failure | 400 |

---

## Catalog API (reference module)

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/products?page=1&pageSize=20` | List products (paginated) |
| GET | `/api/products/{id}` | Get product by id |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

---

## Host setup

```csharp
builder.Services.AddLightAppFire(builder.Configuration, b => b.AddModule<CatalogModule>());

var app = builder.Build();
app.UseLightAppFire();
app.MapLightAppFireModules();
```

---

## Testing

- **18** unit tests (Result, Guard, module ordering, problem details, status mapping)
- **9** integration tests (full CRUD, validation, correlation id)

Run: `dotnet test LightAppFire.slnx`
