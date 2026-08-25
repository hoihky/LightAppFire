# LightAppFire Feature List

Complete catalog of planned and delivered features. See [ROADMAP.md](ROADMAP.md) for delivery phases.

**Legend:** ✅ Delivered · 🚧 In progress · ⬜ Planned

---

## Core Framework Kernel

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-01 | Module system (`IAppModule`, dependency ordering) | 1 | ✅ |
| F-02 | Composition root (`AddLightAppFire`) | 1 | ✅ |
| F-03 | Assembly scanning per module namespace | 1 | ✅ |
| F-04 | Result pattern (`Result` / `Result<T>`) | 1 | ✅ |
| F-05 | Error model (`AppError` → Problem Details) | 2 | ✅ |
| F-07 | Clock abstraction (`ISystemClock`) | 2 | ✅ |
| F-08 | Correlation ID propagation | 2 | ✅ |
| F-09 | Request context (`IRequestContext`) | 2 | ✅ |
| F-10 | Options validation at startup | 4 | ✅ |

---

## Domain Layer Primitives

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-11 | Entity base (`Entity<TId>`) | 1 | ✅ |
| F-12 | Aggregate root | 1 | ✅ |
| F-13 | Value objects | 1 | ✅ |
| F-14 | Domain events (`IDomainEvent`) | 3 | ✅ |
| F-15 | Specification pattern | 3 | ✅ |
| F-16 | Auditable entity | 3 | ✅ |
| F-17 | Soft delete | 3 | ✅ |
| F-18 | Multi-tenancy marker | 5 | ⬜ |

---

## Application Layer (CQRS + LightMediator)

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-19 | Command/Query conventions | 1 | ✅ |
| F-20 | Validation middleware | 2 | ✅ |
| F-21 | Logging middleware | 1 | ✅ |
| F-22 | Transaction middleware | 2 | ✅ |
| F-25 | Configurable pipeline ordering | 2 | ✅ |
| F-28 | Handler-not-found HTTP mapping | 2 | ✅ |
| F-29 | Mediator startup validation | 1 | ✅ |

---

## Mapping (LightMapper)

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-30 | Entity → DTO mapping conventions | 1 | ✅ |
| F-31 | Bidirectional maps | 2 | ⬜ |
| F-32 | After-map hooks | 2 | ⬜ |
| F-33 | DI registration (`AddLightMapperMappers`) | 1 | ✅ |
| F-34 | Ignore sensitive fields | 2 | ⬜ |
| F-35 | Nested/collection map patterns | 2 | ⬜ |
| F-36 | API request/response boundary separation | 2 | ⬜ |

---

## Persistence & Data Access

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-37 | Repository abstraction | 1 | ✅ |
| F-38 | Unit of Work | 1 | ✅ |
| F-39 | EF Core DbContext base | 3 | ✅ |
| F-40 | Global query filters | 3 | ✅ |
| F-41 | SaveChanges interceptor | 3 | ✅ |
| F-42 | Per-module migrations | 3 | ✅ |
| F-43 | Pagination (`PagedResult<T>`) | 2 | ✅ |
| F-44 | Specification → EF evaluator | 3 | ✅ |

---

## API / Presentation Layer

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-45 | Controller base | 2 | ⬜ |
| F-46 | Minimal API extensions | 1 | ✅ |
| F-47 | Problem Details exception handler | 2 | ✅ |
| F-48 | Validation error responses | 2 | ✅ |
| F-49 | OpenAPI / Swagger | 0 | ✅ |
| F-50 | API versioning | 4 | ✅ |
| F-51 | Rate limiting | 4 | ✅ |
| F-52 | CORS policy conventions | 4 | ✅ |
| F-53 | Health checks | 4 | ✅ |
| F-54 | HATEOAS (optional) | 6 | ⬜ |

---

## Cross-Cutting Infrastructure

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-55 | Structured logging enrichers | 2 | ⬜ |
| F-56 | OpenTelemetry | 5 | ⬜ |
| F-57 | Memory + Redis caching | 5 | ⬜ |
| F-58 | Background jobs | 5 | ⬜ |
| F-59 | Outbox pattern | 3–5 | ✅ (stub) |
| F-60 | Idempotency middleware | 4 | ✅ |
| F-61 | File storage abstraction | 5 | ⬜ |
| F-62 | Email sender abstraction | 5 | ⬜ |
| F-63 | Feature flags | 5 | ⬜ |
| F-64 | Localization | 6 | ⬜ |

---

## Security

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-65 | JWT + cookie authentication | 5 | ⬜ |
| F-66 | Policy-based authorization | 5 | ⬜ |
| F-67 | Current user service | 5 | ⬜ |
| F-68 | Data protection | 5 | ⬜ |
| F-69 | Secrets configuration | 2 | ⬜ |
| F-70 | Anti-forgery (MVC) | 7 | ⬜ |

---

## Developer Experience

| ID | Feature | Phase | Status |
|----|---------|-------|--------|
| F-71 | `dotnet new` templates | 6 | ⬜ |
| F-72 | Reference sample modules | 1 | ✅ |
| F-73 | Architecture tests (NetArchTest) | 6 | ⬜ |
| F-74 | Module generator CLI | 6 | ⬜ |
| F-75 | Documentation site | 6 | ⬜ |
| F-76 | Diagnostic endpoint (dev) | 4 | ✅ |
| F-77 | Integration test harness | 1 | ✅ |

---

## Design Patterns

| Pattern | Location |
|---------|----------|
| CQRS | LightMediator commands/queries |
| Mediator | `IMediator` |
| Pipeline / Chain of Responsibility | `IRequestMiddleware<,>` |
| Repository | `IRepository<T>` |
| Unit of Work | `IUnitOfWork` |
| Specification | `ISpecification<T>` (Phase 3) |
| Domain Events | `INotification` + outbox (Phase 3) |
| Result / Railway-oriented | `Result<T>` |
| Module / Plugin | `IAppModule` |
| Strategy | Swappable providers (Phase 5) |
| Decorator | Middleware wrapping handlers |
| Facade | `Maps`, `AddLightAppFire()` |
| Options | `IOptions<T>` modules (Phase 2) |

---

## Non-Goals (v1)

- Full microservices orchestration / saga framework
- GraphQL server in core
- Built-in admin UI
- ORM alternatives beyond EF Core in core
- Event sourcing as default
- Replacing LightMediator or LightMapper in core
