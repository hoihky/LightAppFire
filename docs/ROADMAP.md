# LightAppFire Development Roadmap

LightAppFire is a lightweight ASP.NET Core foundation for Web APIs and web applications built as a **modular monolith** with **Clean Architecture** and **CQRS**, powered by [LightMediator](../README.md) and [LightMapper](../README.md).

---

## Phase 0 — Foundation & Governance (Weeks 1–2)

**Goal:** Repository skeleton, conventions, CI, empty runnable host.

| Deliverable | Details |
|-------------|---------|
| Solution scaffold | Framework + Host + sample module folders |
| Coding standards | Naming, layer rules, module layout (`docs/CODING_STANDARDS.md`) |
| CI pipeline | `dotnet build`, `dotnet test` on push/PR |
| Package references | Project-reference LightMediator + LightMapper |
| Empty API host | `/health` returns 200, OpenAPI in Development |

**Exit criteria:** Clean build, tests pass, architecture test project exists.

**Status:** ✅ Complete.

---

## Phase 1 — Core Kernel (Weeks 3–5)

**Goal:** Minimal framework that boots, registers modules, dispatches one command.

| Deliverable | Features |
|-------------|----------|
| `LightAppFire.Abstractions` | `IAppModule`, `Result<T>`, `AppError`, `IUnitOfWork` |
| `LightAppFire.Core` | `Entity<TId>`, `AggregateRoot`, `ValueObject`, `Guard` |
| `LightAppFire.Hosting` | `AddLightAppFire()`, module discovery, ordered registration |
| `LightAppFire.Application` | LightMediator registration wrapper, logging middleware |
| Reference module | **Catalog**: CreateProduct command end-to-end (in-memory store) |
| Tests | Unit tests for Result, module registration, one handler integration test |

**Exit criteria:** POST `/api/products` creates product via mediator; handler registered from module assembly.

**Status:** ✅ Complete.

---

## Phase 2 — Application Pipeline (Weeks 6–8)

**Goal:** Production-grade CQRS pipeline with validation, errors, mapping.

| Deliverable | Features |
|-------------|----------|
| Validation middleware | FluentValidation integration, 400 Problem Details |
| Transaction middleware | `IUnitOfWork` scope for commands |
| Exception middleware | Global handler, dev vs prod error detail |
| LightMapper integration | Module mapping setup, `[LightMap]` for Entity ↔ DTO |
| Correlation + request context | HTTP middleware → scoped `IRequestContext` |
| Result → HTTP mapping | Controller/minimal API helpers |
| Catalog module extended | GetProduct query, list with pagination, update, delete |

**Exit criteria:** Full CRUD with validation errors, mapped DTOs, structured logs with correlation id.

**Status:** ✅ Complete.

---

## Phase 3 — Persistence Layer (Weeks 9–12)

**Goal:** EF Core as default persistence with Clean Architecture compliance.

| Deliverable | Features |
|-------------|----------|
| `Infrastructure.EntityFrameworkCore` | Base DbContext, repositories, specifications |
| Auditing interceptor | Created/modified metadata |
| Soft delete filter | Global query filter |
| Domain events dispatch | Collect on SaveChanges, publish via mediator |
| Migrations | Initial Catalog schema |
| Outbox (basic) | Table + background dispatcher stub |
| Integration tests | Testcontainers or SQLite in-memory |

**Exit criteria:** Catalog module persists to database; domain events fire after commit.

**Status:** ✅ Complete. See [PHASE3.md](PHASE3.md).

---

## Phase 4 — API Platform (Weeks 13–15)

**Goal:** Complete Web API foundation for real projects.

| Deliverable | Features |
|-------------|----------|
| OpenAPI enhancements | Schemas for Result, validation errors |
| API versioning | v1 default, extensible |
| Health checks | DB, Redis (optional), custom module checks |
| Rate limiting | Config-driven policies |
| Idempotency middleware | For POST commands |
| Caching middleware | Query cache with invalidation on commands |
| Pagination standard | `PagedRequest` / `PagedResult<T>` |
| Diagnostic endpoint | Dev-only module/handler listing |

**Exit criteria:** API passes smoke tests; OpenAPI documents all Catalog endpoints; health checks report DB status.

**Status:** ✅ Complete. See [PHASE4.md](PHASE4.md).

---

## Phase 5 — Plug-in Modules (Weeks 16–20)

**Goal:** Optional packages teams enable with one line of configuration.

| Package | Priority |
|---------|----------|
| Identity (JWT) | High |
| Redis cache | High |
| OpenTelemetry | High |
| Background jobs | Medium |
| Email | Medium |
| File storage | Medium |
| Feature flags | Low |
| Outbox (full) | Medium |

**Second reference module:** **Identity** (register, login, refresh token).

**Exit criteria:** Host can enable Identity + Redis with config-only changes; auth-protected Catalog endpoints work.

---

## Phase 6 — Templates & DX (Weeks 21–24)

**Goal:** Developers scaffold projects in minutes.

| Deliverable | Details |
|-------------|---------|
| `dotnet new lightappfire-api` | Host + one sample module + EF + OpenAPI |
| `dotnet new lightappfire-module` | Domain + Application + Infrastructure stub |
| Architecture tests template | Layer dependency rules included |
| Programming guide | Module authoring, middleware authoring, mapping guide |
| Sample deployment | Docker compose (API + PostgreSQL + Redis) |

**Exit criteria:** New project from template builds and runs without manual edits.

---

## Phase 7 — Web Application Host (Weeks 25–28)

**Goal:** Support server-rendered apps (optional track).

| Deliverable | Features |
|-------------|----------|
| `LightAppFire.Web` | MVC/Razor integration, anti-forgery |
| `lightappfire-web` template | MVC + Identity UI stub |
| Shared application layer | Same handlers for API and web |

**Exit criteria:** Single module serves both REST API and Razor pages from one host.

---

## Phase 8 — Hardening & Release (Weeks 29–32)

**Goal:** Stable v1.0 release.

| Activity | Details |
|----------|---------|
| Performance benchmarks | Mediator + mapper hot path vs baseline |
| Security review | Auth flows, input validation, secrets |
| Breaking change policy | SemVer, migration guide |
| NuGet packaging | Framework packages published |
| Load testing | Catalog API under concurrent load |
| Documentation freeze | API reference, troubleshooting |

**Exit criteria:** v1.0.0 tagged; NuGet packages published; sample deployable to production-like environment.

---

## Implementation Order Summary

```
Phase 0  Scaffold + CI
   ↓
Phase 1  Module system + Result + Mediator + in-memory Catalog
   ↓
Phase 2  Validation + Mapping + Problem Details + Request context
   ↓
Phase 3  EF Core + Repository + Domain events + Outbox stub
   ↓
Phase 4  OpenAPI + Health + Caching + Idempotency + Pagination
   ↓
Phase 5  Identity + Redis + OpenTelemetry plug-ins
   ↓
Phase 6  dotnet templates + docs + Docker sample
   ↓
Phase 7  Web/MVC host (optional track)
   ↓
Phase 8  v1.0 release hardening
```

---

## Success Metrics

| Metric | Target |
|--------|--------|
| Time to first API endpoint | < 15 minutes from template |
| Framework overhead per request | < 2 ms excluding business logic |
| Package count for minimal API | ≤ 5 NuGet references |
| Module add time | < 30 minutes with module template |
| Test coverage (framework core) | ≥ 80% |
| Architecture test pass | 100% on CI |
