# Phase 3 — Persistence Layer

Phase 3 replaces in-memory Catalog storage with EF Core persistence, adds auditing, soft delete, domain events, and a transactional outbox stub.

---

## Framework: `LightAppFire.Infrastructure.EntityFrameworkCore`

| Component | Pattern | Responsibility |
|-----------|---------|----------------|
| `BaseDbContext` | Template Method | Soft-delete filters, domain event collection, outbox enqueue, post-commit dispatch |
| `EfUnitOfWork<TContext>` | Unit of Work | EF transaction lifecycle for command pipeline |
| `EfRepository<,,>` | Repository | Shared CRUD primitives for module repositories |
| `SpecificationEvaluator` | Specification | Applies `ISpecification<T>` to `IQueryable<T>` |
| `AuditSaveChangesInterceptor` | Interceptor | Sets `Created*` / `Modified*` from `ISystemClock` + `ICurrentUser` |
| `OutboxMessage` | Outbox | Stores serialized domain events in the same transaction |
| `OutboxDispatcherHostedService` | Background Service | Stub dispatcher (logs pending messages) |
| `AddLightAppFireDbContext<TContext>()` | Facade | Registers context, interceptor, UoW, outbox hosted service |

---

## Application Layer

| Component | Pattern | Responsibility |
|-----------|---------|----------------|
| `IDomainEventDispatcher` | Mediator-style facade | Dispatches events after SaveChanges commit |
| `DomainEventDispatcher` | Composite | Invokes all `IDomainEventHandler<T>` registrations |
| `AddDomainEventDispatching()` | DI extension | Registers dispatcher infrastructure |
| `AddDomainEventHandler<,>()` | DI extension | Registers typed domain event handlers |

Domain events are **not** dispatched through LightMediator. They use a dedicated handler pipeline to keep persistence side effects separate from request/command handling.

---

## Catalog Module Changes

### Domain

- `Product` extends `AuditableAggregateRoot<Guid>`
- Domain events: `ProductCreatedDomainEvent`, `ProductUpdatedDomainEvent`, `ProductDeletedDomainEvent`
- `Product.Delete()` performs soft delete via `MarkAsDeleted()`

### Infrastructure

- `CatalogDbContext` extends `BaseDbContext`
- `ProductConfiguration` maps product columns and constraints
- `EfProductRepository` implements `IProductRepository`
- `InitialCatalog` EF migration under `Persistence/Migrations/`
- `CatalogModule.MigrateCatalogDatabaseAsync()` applies migrations at startup

### Configuration

`appsettings.json`:

```json
"ConnectionStrings": {
  "Catalog": "Data Source=catalog.db"
}
```

---

## SaveChanges Flow

```
SaveChangesAsync
  ├─ Collect domain events from tracked IHasDomainEvents entities
  ├─ Enqueue OutboxMessage rows (same transaction)
  ├─ AuditSaveChangesInterceptor applies Created/Modified metadata
  ├─ EF persists changes
  └─ IDomainEventDispatcher invokes registered handlers
```

---

## Testing

| Project | Coverage |
|---------|----------|
| `LightAppFire.Infrastructure.EntityFrameworkCore.Tests` | DbContext, soft delete, outbox, UoW, repository, specification evaluator, audit interceptor |
| `LightAppFire.Core.Tests` | Aggregate domain events, auditable/soft delete, dispatcher |
| `LightAppFire.Api.Host.Tests` | End-to-end CRUD against isolated SQLite database per test factory |

Integration tests use `CatalogApiFactory` with a temporary SQLite file and startup migrations.

---

## Exit Criteria

- [x] Catalog persists to SQLite via EF Core
- [x] Auditing metadata populated on insert/update
- [x] Soft-deleted products excluded from default queries
- [x] Domain events dispatched after successful SaveChanges
- [x] Outbox rows written in the same transaction
- [x] Initial migration created and applied at startup
- [x] Expanded unit and integration test coverage
