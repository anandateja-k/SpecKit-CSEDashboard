# Plan — Clusters Management

> Implementation strategy for the Clusters listing and detail pages.

---

## Feature Name

`clusters-management`

## Architecture Decisions

- Cluster data is **seeded on startup** from live Kubernetes contexts by the `DataSeederHostedService`. The clusters list and detail pages read from the database, not live K8s.
- Two separate pages: list (`ClustersComponent`) and detail (`ClusterDetailComponent`), connected by route parameter.
- Deployments for a cluster are fetched via a separate query (`GetDeploymentsByClusterQuery`) to keep concern separation and allow independent caching.

---

## Backend Implementation

### Domain Layer
- **Entities:** `KubernetesCluster` (root), `Namespace`, `Deployment`, `Pod`.
- **Interfaces:** `IClusterRepository` (GetAll, GetById, GetWithDetails), `IDeploymentRepository` (GetByCluster).

### Application Layer
- **Queries:**
  - `GetAllClustersQuery` → returns `ClusterDto[]` with computed NamespaceCount, DeploymentCount, PodCount.
  - `GetClusterByIdQuery(Guid Id)` → returns `ClusterDto?` with full details.
  - `GetDeploymentsByClusterQuery(Guid ClusterId)` → returns `DeploymentDto[]`.
- **DTOs:** `ClusterDto` (with computed count properties), `DeploymentDto` (with namespace/cluster name navigation).
- **Mappings:** `ClusterDto` maps from `KubernetesCluster` with custom member mappings for computed counts (Namespaces.Count, Namespaces.SelectMany(Deployments).Count, etc.).

### Infrastructure Layer
- `ClusterRepository`: EF Core queries with Include chains for eager loading nested entities.
- `DeploymentRepository.GetDeploymentsByClusterAsync()`: Joins through Namespace → Cluster to filter by ClusterId.

### API Layer
- **Controller:** `ClustersController` at `/api/clusters`.
- `GET /api/clusters` → `_mediator.Send(new GetAllClustersQuery())`.
- `GET /api/clusters/{id}` → `_mediator.Send(new GetClusterByIdQuery(id))`. Returns 404 if null.
- `GET /api/clusters/{id}/deployments` → `_mediator.Send(new GetDeploymentsByClusterQuery(id))`.

---

## Frontend Implementation

### Components
- **`ClustersComponent`** (`/clusters`) — list page.
  - Fetches all clusters via `DashboardService.getClusters()`.
  - Renders clickable cluster rows with icon, metadata, mini stats, and status badge.
  - Router navigation on row click.
- **`ClusterDetailComponent`** (`/clusters/:id`) — detail page.
  - Reads `:id` from route params.
  - Fetches cluster detail + deployments in parallel.
  - Renders header, stat cards, and deployments table.

### Services
- `DashboardService.getClusters(): Observable<Cluster[]>`
- `DashboardService.getClusterById(id): Observable<Cluster>`
- `DashboardService.getClusterDeployments(id): Observable<Deployment[]>`

### Routing
- `/clusters` → lazy-loaded `ClustersComponent`.
- `/clusters/:id` → lazy-loaded `ClusterDetailComponent`.

---

## Data Flow

```
Clusters List:
  User navigates to /clusters
  → ClustersComponent.ngOnInit()
  → DashboardService.getClusters()
  → GET /api/clusters
  → GetAllClustersQueryHandler → ClusterRepository.GetAllClustersAsync()
  → Returns ClusterDto[] with computed counts
  → Component renders cluster rows

Cluster Detail:
  User clicks cluster row → /clusters/:id
  → ClusterDetailComponent.ngOnInit()
  → DashboardService.getClusterById(id) + getClusterDeployments(id)
  → GET /api/clusters/{id} + GET /api/clusters/{id}/deployments
  → Returns cluster details + deployment list
  → Component renders header, stats, and deployments table
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Stale cluster data after seeding | Medium | LastSyncedAt field tracks freshness; future: add manual resync. |
| Large deployment tables per cluster | Low | deployments scoped to cluster; pagination can be added if needed. |
| Cluster ID not found (direct URL access) | Low | API returns 404; UI shows error state. |
