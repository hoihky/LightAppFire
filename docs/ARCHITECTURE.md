# LightAppFire Architecture

## Vision

LightAppFire is a lightweight ASP.NET Core foundation for **Web APIs** and **web applications** as a **modular monolith** with **Clean Architecture** and **CQRS**.

| Principle | Application |
|-----------|-------------|
| Lightweight | Thin abstractions, opt-in modules |
| Fast to start | Runnable API from template in minutes |
| Opinionated | Layer boundaries, module layout, CQRS conventions |
| Flexible | Swap persistence, auth, cache via interfaces |
| Extensible | Module system, middleware pipeline, plug-in packages |

**First-party dependencies:** LightMediator (CQRS bus), LightMapper (compile-time mapping).

**Target runtime:** .NET 10, ASP.NET Core minimal hosting.

---

## Layer Diagram

```
┌─────────────────────────────────────────────────────────────┐
│  Host (LightAppFire.Api.Host)                               │
│  Program.cs, module composition, middleware pipeline        │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│  Hosting (LightAppFire.Hosting)                             │
│  AddLightAppFire(), module registration, endpoint mapping   │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│  Module Infrastructure (*.Infrastructure)                   │
│  IAppModule, repositories, persistence adapters             │
└──────────────────────────┬──────────────────────────────────┘
                           │ IMediator.SendAsync
┌──────────────────────────▼──────────────────────────────────┐
│  Module Application (*.Application)                         │
│  Commands, Queries, Handlers, DTOs, Mappings                │
└──────────────────────────┬──────────────────────────────────┘
                           │ uses
┌──────────────────────────▼──────────────────────────────────┐
│  Module Domain (*.Domain)                                   │
│  Entities, Value Objects, Domain Events                     │
└─────────────────────────────────────────────────────────────┘

Shared framework (referenced by modules):
  LightAppFire.Abstractions  — contracts, Result, IAppModule
  LightAppFire.Core          — Entity, AggregateRoot, Guard
  LightAppFire.Application   — mediator helpers, middleware
```

**Dependency rule:** Domain depends on nothing. Application → Domain + Abstractions. Infrastructure → Application + Domain. Host → all (composition root only).

---

## Modular Monolith

Each business capability is a **module** — a vertical slice with Domain, Application, and Infrastructure projects.

```
src/
├── Framework/
│   ├── LightAppFire.Abstractions/
│   ├── LightAppFire.Core/
│   ├── LightAppFire.Application/
│   └── LightAppFire.Hosting/
├── Modules/
│   └── Catalog/
│       ├── LightAppFire.Modules.Catalog.Domain/
│       ├── LightAppFire.Modules.Catalog.Application/
│       └── LightAppFire.Modules.Catalog.Infrastructure/
└── Hosts/
    └── LightAppFire.Api.Host/
```

### Module contract

Every module implements `IAppModule`:

- `Name` — unique module identifier
- `DependsOn` — other module names (topological registration order)
- `ConfigureServices` — DI registration, mediator handlers, mappers
- `MapEndpoints` — minimal API or route mapping

Modules communicate in-process via LightMediator. Boundaries are preserved for future extraction to separate services.

---

## CQRS Flow

```
HTTP Request
    → CorrelationIdMiddleware → IRequestContext
    → Minimal API / Controller
        → IMediator.SendAsync(Command | Query)
            → LoggingMiddleware (outer)
                → ValidationMiddleware (FluentValidation)
                    → TransactionMiddleware (commands only)
                        → IRequestHandler
                            → Domain logic / Repository
                            → LightMapper (read model → DTO)
                        → Result<T>
    → ResultHttpExtensions / Problem Details
```

- **Commands:** `IRequest<Result<T>>` + `ITransactionalRequest`
- **Queries:** `IRequest<Result<T>>`
- **Side effects:** `INotification` handlers (Phase 3+)

---

## LightMediator Integration

| Concern | Mechanism |
|---------|-----------|
| Commands / queries | `IRequest<TResponse>`, `IRequestHandler<,>` |
| Domain / integration events | `INotification`, `INotificationHandler<>` |
| Cross-cutting behavior | Open-generic `IRequestMiddleware<,>` |
| Handler discovery | `RegisterHandlersFromAssembly` + namespace filter per module |
| Startup safety | `.Validate()` — one handler per request type |

Register per module in `ConfigureServices`:

```csharp
services.AddLightMediator(registration =>
{
    registration
        .Where(type => type.Namespace?.StartsWith("LightAppFire.Modules.Catalog") == true)
        .RegisterHandlersFromAssembly(typeof(CreateProductHandler).Assembly)
        .AddOpenRequestMiddleware(typeof(LoggingMiddleware<,>))
        .Validate();
});
```

---

## LightMapper Integration

Mapping pairs live in the **Application** assembly (generator requirement).

| Mapping | Convention |
|---------|------------|
| Entity → Response DTO | `[LightMap(typeof(ProductDto))]` on an Application-layer read model; project from domain via `ToReadModel()` |
| Create flows | Domain factory methods; project to read model; map to DTO with LightMapper |
| Update flows | Bidirectional maps or `MapTo` (Phase 2) |
| DI | `[assembly: GenerateLightMapperServiceRegistrations]` + `AddLightMapperMappers()` |

---

## Module Folder Layout

```
LightAppFire.Modules.{Name}/
├── Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   └── Events/           (Phase 3+)
├── Application/
│   ├── Commands/
│   ├── Queries/          (Phase 2+)
│   ├── Handlers/
│   ├── Dtos/
│   ├── Mappings/         # [LightMap] partial types
│   └── Abstractions/     # IRepository, module interfaces
└── Infrastructure/
    ├── Persistence/
    └── {Name}Module.cs   # IAppModule
```

---

## Solution Packages (Planned)

| Package | Role |
|---------|------|
| `LightAppFire.Abstractions` | `IAppModule`, `Result`, `IUnitOfWork` |
| `LightAppFire.Core` | Domain primitives |
| `LightAppFire.Application` | Mediator middleware, registration helpers |
| `LightAppFire.Hosting` | Host composition |
| `LightAppFire.Infrastructure.EntityFrameworkCore` | Phase 3 |
| `LightAppFire.Infrastructure.Identity` | Phase 5 |
| Plug-ins | Redis, OpenTelemetry, Outbox, etc. |
