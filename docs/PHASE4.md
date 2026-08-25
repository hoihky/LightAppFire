# Phase 4 — API Platform

Phase 4 turns the runnable host into a production-ready Web API foundation with versioned routes, platform middleware, health probes, and expanded OpenAPI metadata.

---

## Configuration (`LightAppFire` section)

All platform features bind to the `LightAppFire` configuration section and validate at startup via `IValidateOptions<LightAppFireOptions>`.

| Section | Purpose |
|---------|---------|
| `ApiVersioning` | Default URL version segment (`/api/v1/...`) |
| `Cors` | Optional CORS policy for browser clients |
| `RateLimiting` | Fixed-window per-IP throttling |
| `QueryCaching` | Mediator query response cache |
| `Idempotency` | HTTP POST replay via `Idempotency-Key` header |

Example (`appsettings.json`):

```json
"LightAppFire": {
  "ApiVersioning": { "DefaultVersion": "1" },
  "Cors": {
    "Enabled": true,
    "AllowedOrigins": [ "http://localhost:3000" ]
  },
  "RateLimiting": {
    "Enabled": true,
    "PermitLimit": 100,
    "WindowSeconds": 60
  },
  "QueryCaching": { "Enabled": true, "DefaultDurationSeconds": 60 },
  "Idempotency": { "Enabled": true, "HeaderName": "Idempotency-Key" }
}
```

---

## API Versioning

| Component | Pattern | Responsibility |
|-----------|---------|----------------|
| `ApiVersioningOptions` | Options | Default version string |
| `ApiRouteBuilder` | Factory | Builds versioned resource paths |
| `MapVersionedApiGroup()` | Facade | Creates `/api/v{version}/{resource}` groups |

Catalog endpoints now live under **`/api/v1/products`**.

---

## HTTP Pipeline (after Phase 4)

```
CorrelationIdMiddleware
  → CORS (optional)
  → RateLimiter (optional)
  → IdempotencyMiddleware (optional, POST + header)
  → ExceptionHandler
  → Module endpoints
```

---

## Mediator Pipeline (query caching)

```
LoggingMiddleware
  → ValidationMiddleware
  → QueryCachingMiddleware   ← NEW
  → TransactionMiddleware
  → Handler
```

| Interface | Role |
|-----------|------|
| `ICacheableQuery` | Marks cacheable queries (`CacheKey`, `CacheDuration`) |
| `ICacheRegionProvider` | Names a cache region for grouped invalidation |
| `IQueryCache` | Stores/invalidates cached query responses |

Commands implementing `ITransactionalRequest` + `ICacheRegionProvider` invalidate their region after a successful commit.

---

## Health Checks

| Endpoint | Purpose |
|----------|---------|
| `GET /health` | All registered checks |
| `GET /health/ready` | Checks tagged `ready` (Catalog DB) |

Modules implement optional `IHealthCheckContributor` to register checks (Catalog uses `AddDbContextCheck`).

---

## Idempotency

`IdempotencyMiddleware` captures successful POST responses when the configured header is present and replays them for duplicate requests within the retention window.

Uses `IIdempotencyStore` (`MemoryIdempotencyStore` by default).

---

## Rate Limiting

Fixed-window limiter partitioned by remote IP. Rejected requests return RFC 7807-compatible JSON with status **429**.

Apply to route groups via:

```csharp
group.RequireRateLimiting(LightAppFireRateLimitingPolicy.Default);
```

---

## OpenAPI

`Program.cs` registers an OpenAPI document transformer that sets API title, description, and version metadata for all Catalog endpoints.

---

## Diagnostics (Development)

`GET /diagnostics` lists registered modules and the active API version. Excluded from OpenAPI description.

---

## Testing

| Project | Coverage |
|---------|----------|
| `LightAppFire.Core.Tests` | Options validation, route builder, query cache, idempotency store |
| `LightAppFire.Api.Host.Tests` | Versioned routes, health/ready, CORS, idempotency, cache invalidation, rate limiting |

Integration tests disable rate limiting by default via `CatalogApiFactory` settings override.

---

## Exit Criteria

- [x] Versioned Catalog CRUD under `/api/v1/products`
- [x] Startup options validation
- [x] CORS policy from configuration
- [x] Config-driven rate limiting with 429 responses
- [x] Query caching with command invalidation
- [x] POST idempotency via header
- [x] Health checks including database readiness
- [x] OpenAPI ProblemDetails schema
- [x] Development diagnostics endpoint
- [x] Expanded unit and integration tests
