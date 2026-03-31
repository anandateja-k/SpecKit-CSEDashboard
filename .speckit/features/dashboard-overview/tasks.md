# Tasks — Dashboard Overview

> Ordered task breakdown for the Dashboard Overview feature.

---

## Feature Name

`dashboard-overview`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Domain & Data Layer
- [x] Task 1.1: Define `KubernetesCluster` entity with properties (Id, Name, Region, KubernetesVersion, Status, NodeCount, LastSyncedAt) and `Namespaces` navigation collection.
- [x] Task 1.2: Define `Namespace` entity with `Deployments` and `CronJobs` navigation collections.
- [x] Task 1.3: Define `Deployment` entity with `Pods` navigation collection and resource fields (CpuRequest, MemoryRequest, etc.).
- [x] Task 1.4: Define `Pod` entity with runtime fields (Status, NodeName, PodIP, RestartCount, Phase).
- [x] Task 1.5: Define `CronJobInfo` entity with schedule and status fields.
- [x] Task 1.6: Define `ServiceInfo` entity with type, environment, category, and metadata fields.
- [x] Task 1.7: Define `IClusterRepository` with `GetAllClustersAsync()` method.
- [x] Task 1.8: Define `IServiceInfoRepository` with `GetAllServicesAsync()` method.

### Phase 2: Application Layer
- [x] Task 2.1: Create `DashboardSummaryDto` with total counts, health metrics, cluster list, and environment summaries.
- [x] Task 2.2: Create `ClusterDto` with computed counts (NamespaceCount, DeploymentCount, PodCount).
- [x] Task 2.3: Create `EnvironmentSummaryDto` with per-environment service breakdowns.
- [x] Task 2.4: Create `GetDashboardSummaryQuery` as empty MediatR request record.
- [x] Task 2.5: Implement `GetDashboardSummaryQueryHandler` — aggregate clusters and services into summary DTO.
- [x] Task 2.6: Configure AutoMapper profile for `KubernetesCluster` → `ClusterDto` with custom member mappings.

### Phase 3: Infrastructure Layer
- [x] Task 3.1: Implement `ClusterRepository` with eager loading (Include Namespaces → Deployments → Pods, Namespaces → CronJobs).
- [x] Task 3.2: Implement `ServiceInfoRepository` with ordered query.
- [x] Task 3.3: Configure `DashboardDbContext` with entity relationships and cascade deletes.

### Phase 4: API Layer
- [x] Task 4.1: Create `DashboardController` with route prefix `/api/dashboard`.
- [x] Task 4.2: Implement `GET /api/dashboard/summary` endpoint dispatching `GetDashboardSummaryQuery` via MediatR.

### Phase 5: Frontend
- [x] Task 5.1: Define `DashboardSummary`, `Cluster`, `EnvironmentSummary` TypeScript interfaces in `dashboard.models.ts`.
- [x] Task 5.2: Add `getDashboardSummary()` method to `DashboardService`.
- [x] Task 5.3: Create `DashboardComponent` with loading, error, and data states.
- [x] Task 5.4: Implement stat cards grid using `StatCardComponent` (6 cards with brand colors).
- [x] Task 5.5: Implement cluster cards grid with status indicators and click navigation to `/clusters/:id`.
- [x] Task 5.6: Implement environment summary section with proportional bar charts.
- [x] Task 5.7: Add skeleton loader for loading state.
- [x] Task 5.8: Add error state UI with retry button.
- [x] Task 5.9: Configure lazy-loaded route `/home/internal` → `DashboardComponent`.

### Phase 6: Testing & Polish
- [x] Task 6.1: Verify dashboard loads with seeded data.
- [x] Task 6.2: Verify error state displays on API failure.
- [x] Task 6.3: Verify cluster card navigation works.

---

## Notes

- Dashboard aggregation is done server-side in the handler to minimize frontend complexity.
- The `DataSeederHostedService` must complete before meaningful data appears on the dashboard.
- Environment summary grouping uses the environment field from `ServiceInfo` entities.
