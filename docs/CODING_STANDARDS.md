# LightAppFire Coding Standards

Conventions for contributors and module authors.

---

## General

- Target **.NET 10** with `ImplicitUsings` and `Nullable` enabled.
- Prefer **records** for commands, queries, DTOs, and value objects where immutability fits.
- Use **sealed** classes by default unless extension is intentional.
- No business logic in the Host project — composition only.
- Avoid exception-driven control flow for expected business failures; use `Result<T>`.

---

## Naming

| Artifact | Convention | Example |
|----------|------------|---------|
| Command | `{Verb}{Entity}Command` | `CreateProductCommand` |
| Query | `{Verb}{Entity}Query` | `GetProductByIdQuery` |
| Handler | `{CommandOrQuery}Handler` | `CreateProductHandler` |
| DTO | `{Entity}Dto` | `ProductDto` |
| Repository interface | `I{Entity}Repository` | `IProductRepository` |
| Module class | `{Name}Module` | `CatalogModule` |
| Domain entity | Singular noun | `Product` |

---

## Layer Rules

1. **Domain** must not reference Application, Infrastructure, ASP.NET Core, or EF Core.
2. **Application** must not reference Infrastructure or ASP.NET Core.
3. **Infrastructure** implements Application abstractions; no HTTP types.
4. **Host** is the only layer that references all projects and configures the pipeline.

Architecture tests (Phase 6) will enforce these rules in CI.

---

## CQRS

- One handler per request type (enforced by LightMediator `.Validate()`).
- Handlers are **transient** unless stateful dependencies require otherwise.
- Keep handlers thin: orchestrate domain + persistence; no HTTP concerns.
- Register handlers with a **namespace filter** scoped to the module.

---

## Mapping

- Declare `[LightMap]` pairs in the **Application** project.
- Both source and destination types must be `partial`.
- Prefer domain factories (`Product.Create(...)`) over mapping into new entities from DTOs.
- Use `[LightMapIgnore]` for sensitive or server-only fields.

---

## Modules

- Each module exposes exactly one `IAppModule` implementation from Infrastructure.
- Declare `DependsOn` when registration order matters (e.g. Identity before Catalog).
- Map endpoints in `MapEndpoints`; keep route prefixes consistent (`/api/{resource}`).
- Do not register another module's handlers from the wrong module.

---

## Testing

- Unit tests for domain logic and framework primitives (`Result`, `Guard`, module ordering).
- Integration tests use `WebApplicationFactory` for HTTP + mediator flows.
- Test project naming: `LightAppFire.{Area}.Tests`.
- Prefer descriptive test method names: `CreateProduct_WithValidData_ReturnsSuccess`.

---

## Documentation

- Public API surface: XML doc comments on interfaces and extension methods.
- Module README optional; framework docs live under `docs/`.
- Update `docs/FEATURES.md` status when delivering a feature.
