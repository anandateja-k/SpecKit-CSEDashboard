# Plan — APIs

> Implementation strategy for the APIs listing feature.

---

## Feature Name

`apis`

## Architecture Decisions

- APIs are `ServiceInfo` entities with `Type = "API"`. No dedicated API entity.
- The APIs page has the richest table implementation (sorting, multi-filter, pagination, expand, detail) — it serves as the reference pattern for CronJobs and WebApps pages.
- Pod logs are fetched on-demand for the "Deployment" type (default). K8s service finds pods by name prefix matching.
- Direct links to Swagger/Health/URL allow quick external access without leaving the dashboard.

---

## Backend Implementation

### Domain Layer
- **Entity:** `ServiceInfo` (type = "API").
- **Interface:** `IServiceInfoRepository.GetServicesByTypeAsync("API")`.

### Application Layer
- **Query:** Reuses `GetAllServicesQuery(Type: "API")`.

### Infrastructure Layer
- **ServiceInfoRepository:** Filters by Type = "API".
- **KubernetesLiveService.GetPodLogsAsync** for Deployment type:
  1. List pods in namespace.
  2. Filter pods whose name starts with the deployment name.
  3. Read logs from the first matching pod.

### API Layer
- `GET /api/services/apis` — filtered endpoint.
- `GET /api/kubernetes/logs` — shared pod logs endpoint (default type = "Deployment").

---

## Frontend Implementation

### Components
- **`ApisComponent`** (`/apis`) — most feature-rich table page.
  - **State:** `apis[]`, `filtered[]`, `paged[]`, `page`, `pageSize`, `totalPages`, `sortField`, `sortDir`.
  - **Filters:** `searchTerm`, `clusterFilter`, `namespaceFilter`, `environmentFilter`, `statusFilter`.
  - **Methods:**
    - `applyFilters()` — combine all filter constraints.
    - `sort(field)` — toggle sort direction for column.
    - `sortIcon(field)` — return ↑, ↓, or ↕.
    - `sortData()` — sort filtered results.
    - `paginate()` — slice to current page.
    - `goPage(n)` — navigate to page.
    - `toggleLogs(api)` — expand/collapse log row.
    - `fetchLogs(api)` — fetch pod logs from API.
    - `toggleDetail(api)` — show/hide detail modal.
    - `shortCluster(name)` — remove "inmar-finance-" prefix.

### Services
- `DashboardService.getApis(env?): Observable<ServiceInfo[]>`
- `DashboardService.getPodLogs(name, ns, context, type, tailLines): Observable<PodLogsResult>`

### Routing
- `/apis` → lazy-loaded `ApisComponent`.

---

## Data Flow

```
Fetch APIs:
  ngOnInit → getApis() → GET /api/services/apis → store in apis[]
  → applyFilters() → sort() → paginate() → render paged[]

Filter:
  User types in search / selects dropdown → applyFilters() → re-sort → re-paginate

Sort:
  User clicks column header → sort(field) → sortData() → paginate()

View logs:
  Click expand → toggleLogs(api) → fetchLogs() → GET /api/kubernetes/logs → display inline

View detail:
  Click info → toggleDetail(api) → render detail panel/modal
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Multiple pods for same deployment | Low | Service picks first matching pod; logs represent one instance |
| Swagger URL outdated | Low | URL comes from data seeder; manual updates via POST |
| Large dataset pagination performance | Low | Client-side pagination is fast; server-side can be added later |
