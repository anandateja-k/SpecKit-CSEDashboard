# Plan — Deployments

> Implementation strategy for the Deployments listing feature.

---

## Feature Name

`deployments`

## Architecture Decisions

- Single endpoint returns all deployments across clusters — filtering is done client-side for responsiveness.
- DeploymentDto includes `ClusterName` and `NamespaceName` as denormalized fields to avoid extra lookups.
- Filtering (search + status) is performed in the Angular component on the full dataset to enable instant UI feedback.

---

## Backend Implementation

### Domain Layer
- **Entity:** `Deployment` with FK to `Namespace` (which has FK to `KubernetesCluster`).
- **Interface:** `IDeploymentRepository.GetAllDeploymentsAsync()`.

### Application Layer
- **Query:** `GetAllDeploymentsQuery` — empty record.
- **Handler:** `GetAllDeploymentsQueryHandler` — calls repository, maps to `DeploymentDto[]` via AutoMapper.
- **DTO:** `DeploymentDto` with `IMapFrom<Deployment>` and custom mappings for NamespaceName (from `Namespace.Name`) and ClusterName (from `Namespace.Cluster.Name`).

### Infrastructure Layer
- `DeploymentRepository.GetAllDeploymentsAsync()`:
  - Include `Namespace` → `Cluster` for navigation property access.
  - Include `Pods` for pod count.
  - `AsNoTracking()` for read performance.

### API Layer
- **Controller:** `DeploymentsController` at `/api/deployments`.
- **Endpoint:** `GET /api/deployments` → dispatches `GetAllDeploymentsQuery`.

---

## Frontend Implementation

### Components
- **`DeploymentsComponent`** (`/deployments`) — main page.
  - Properties: `deployments[]`, `filtered[]`, `searchTerm`, `statusFilter`, `loading`.
  - `filterDeployments()`: Combines text search + status filter.
  - `setStatusFilter(status)`: Sets the active status filter chip.

### Services
- `DashboardService.getDeployments(): Observable<Deployment[]>`.

### Routing
- `/deployments` → lazy-loaded `DeploymentsComponent`.

---

## Data Flow

```
User navigates to /deployments
  → DeploymentsComponent.ngOnInit()
  → DashboardService.getDeployments()
  → GET /api/deployments
  → GetAllDeploymentsQueryHandler → DeploymentRepository.GetAllDeploymentsAsync()
  → Returns DeploymentDto[] with cluster/namespace names
  → Component stores full dataset, applies filters locally
  → User types in search or clicks status chip → filterDeployments() re-filters
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Large number of deployments impacts page load | Medium | Single fetch + client-side filter is fast; add server-side pagination if >1000 deployments |
| Stale deployment data | Medium | Data seeded at startup; manual refresh via page reload |
