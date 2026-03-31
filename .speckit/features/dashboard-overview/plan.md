# Plan — Dashboard Overview

> Implementation strategy for the Dashboard Overview feature.

---

## Feature Name

`dashboard-overview`

## Architecture Decisions

- The dashboard is a **read-only aggregation view** — no mutations, only a single GET query.
- All aggregation logic lives in the `GetDashboardSummaryQueryHandler` in the Application layer, not in the controller or frontend.
- The handler combines data from both `IClusterRepository` (clusters, namespaces, deployments, pods) and `IServiceInfoRepository` (APIs, CronJobs, WebApps) to build the composite DTO.
- Frontend uses a single API call to `/api/dashboard/summary` and renders from one response object.

---

## Backend Implementation

### Domain Layer
- **Entities used:** `KubernetesCluster`, `Namespace`, `Deployment`, `Pod`, `CronJobInfo`, `ServiceInfo`.
- **Repositories used:** `IClusterRepository.GetAllClustersAsync()`, `IServiceInfoRepository.GetAllServicesAsync()`.

### Application Layer
- **Query:** `GetDashboardSummaryQuery` — empty record, no parameters.
- **Handler:** `GetDashboardSummaryQueryHandler`
  - Fetches all clusters with full entity graph (namespaces → deployments → pods, cronjobs).
  - Fetches all services.
  - Computes totals: clusters, namespaces, deployments, pods, cronjobs.
  - Computes health: healthy/unhealthy deployments, running/failed pods.
  - Groups services by environment to build `EnvironmentSummaryDto[]`.
  - Maps clusters to `ClusterDto[]` with computed counts.
- **DTOs:** `DashboardSummaryDto`, `ClusterDto`, `EnvironmentSummaryDto`.
- **Mapping:** `ClusterDto` implements `IMapFrom<KubernetesCluster>` with custom mapping for computed counts.

### Infrastructure Layer
- `ClusterRepository.GetAllClustersAsync()` — eager loads Namespaces → Deployments → Pods, and Namespaces → CronJobs.
- `ServiceInfoRepository.GetAllServicesAsync()` — ordered by Category, then Name.

### API Layer
- **Controller:** `DashboardController`
- **Endpoint:** `GET /api/dashboard/summary`
- **Handler pattern:** `_mediator.Send(new GetDashboardSummaryQuery())` → returns `DashboardSummaryDto`.

---

## Frontend Implementation

### Components
- **`DashboardComponent`** (`src/app/features/dashboard/`) — main page component.
  - Lazy-loaded via route `/home/internal`.
  - Injects `DashboardService`.
  - Properties: `summary`, `loading`, `error`.
  - Method: `loadData()` — subscribes to `getDashboardSummary()`.

### Services
- `DashboardService.getDashboardSummary(): Observable<DashboardSummary>` — GET request to `/dashboard/summary`.

### Models
- `DashboardSummary`, `Cluster`, `EnvironmentSummary` interfaces in `dashboard.models.ts`.

### Routing
- Route: `/home` → container component.
- Child route: `/home/internal` → `DashboardComponent` (lazy).
- Default redirect: `/` → `/home`.

### Styling
- Grid layout for stat cards (3 columns, responsive to 2 and 1).
- Cluster cards in responsive grid.
- Inmar brand colors for stat card variants.
- Skeleton loader animations during fetch.

---

## Data Flow

```
User navigates to /home/internal
  → DashboardComponent.ngOnInit()
  → DashboardService.getDashboardSummary()
  → HTTP GET /api/dashboard/summary
  → DashboardController.GetSummary()
  → MediatR.Send(GetDashboardSummaryQuery)
  → Handler fetches clusters + services from repositories
  → Handler aggregates into DashboardSummaryDto
  → Response returned to frontend
  → Component renders stat cards + cluster cards + environment bars
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Slow aggregation with many clusters | Medium | Repository uses eager loading with `Include`/`ThenInclude` to minimize queries |
| Large response payload | Low | Single aggregated response is more efficient than multiple calls |
| Data seeder not completed before first dashboard load | Medium | Dashboard retries via Retry button; seeder runs as hosted service on startup |
