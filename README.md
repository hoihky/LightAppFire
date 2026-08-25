# LightAppFire

Lightweight ASP.NET Core foundation for Web APIs and web applications — **Clean Architecture**, **modular monolith**, **CQRS**, powered by [LightMediator](https://github.com/hoihky/lightmediator) and [LightMapper](https://github.com/hoihky/lightmapper).

## Documentation

| Document | Description |
|----------|-------------|
| [Architecture](docs/ARCHITECTURE.md) | Layers, modules, CQRS flow |
| [Roadmap](docs/ROADMAP.md) | Phased development plan |
| [Features](docs/FEATURES.md) | Complete feature catalog |
| [Phase 2](docs/PHASE2.md) | Application pipeline, validation, CRUD |
| [Phase 3](docs/PHASE3.md) | EF Core persistence, domain events, outbox |
| [Phase 4](docs/PHASE4.md) | API versioning, health checks, rate limiting, caching |
| [Coding Standards](docs/CODING_STANDARDS.md) | Conventions for contributors |

## Quick Start

```bash
dotnet run --project src/Hosts/LightAppFire.Api.Host
```

- Health: `GET /health`
- Create product: `POST /api/v1/products` with `{ "name": "Widget", "price": 9.99 }`
- List products: `GET /api/v1/products?page=1&pageSize=20`
- Health: `GET /health` and `GET /health/ready`
- Full CRUD: see [Phase 4 docs](docs/PHASE4.md)

## Build & Test

```bash
dotnet build LightAppFire.slnx
dotnet test LightAppFire.slnx
```

## Solution Layout

```
src/
├── Framework/          # Shared kernel
├── Modules/Catalog/    # Reference module
└── Hosts/              # Runnable applications
tests/                  # Unit and integration tests
docs/                   # Architecture and roadmap
```

## License

MIT
