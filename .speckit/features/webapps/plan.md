# Plan — Web Apps

> Implementation strategy for the Web Apps listing feature.

---

## Feature Name

`webapps`

## Architecture Decisions

- Reuses the same `ServiceInfo` entity and `IServiceInfoRepository.GetServicesByTypeAsync("WebApp")` — no dedicated WebApp entity.
- Pod logs fetched on-demand via the live Kubernetes service, not pre-cached.
- Sorting, filtering, and pagination are all client-side on the fetched dataset.
- WebApps share the same table/detail pattern as APIs and CronJobs components.

---

## Backend Implementation

### Domain Layer
- **Entity:** `ServiceInfo` (type = "WebApp").
- **Interface:** `IServiceInfoRepository.GetServicesByTypeAsync("WebApp")`.

### Application Layer
- **Query:** Reuses `GetAllServicesQuery(Type: "WebApp")`.
- **DTO:** `ServiceInfoDto` — same as all service types.

### Infrastructure Layer
- `ServiceInfoRepository.GetServicesByTypeAsync` filters where `Type == "WebApp"`.
- `KubernetesLiveService.GetPodLogsAsync()` for on-demand log fetching.

### API Layer
- `GET /api/services/webapps` — dedicated endpoint.
- `GET /api/kubernetes/logs` — shared pod logs endpoint.

---

## Frontend Implementation

### Components
- **`WebappsComponent`** (`/webapps`) — advanced table page.
  - Properties: `webapps[]`, `filtered[]`, `paged[]`, `page`, `pageSize`, `totalPages`, `sortField`, `sortDir`, filters.
  - Methods: `applyFilters()`, `sort()`, `paginate()`, `toggleLogs()`, `fetchLogs()`, `toggleDetail()`, `shortCluster()`.

### Services
- `DashboardService.getServices(type: 'WebApp'): Observable<ServiceInfo[]>`
- `DashboardService.getPodLogs(name, ns, context, type, tailLines): Observable<PodLogsResult>`

### Routing
- `/webapps` → lazy-loaded `WebappsComponent`.

---

## Data Flow

```
Fetch web apps:
  ngOnInit → getServices(type='WebApp') → GET /api/services?type=WebApp → display in table

View logs:
  Click expand → fetchLogs(name, namespace, cluster) → GET /api/kubernetes/logs?name&ns&context → display inline

View detail:
  Click info → toggleDetail(webapp) → show detail panel with full metadata
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Pod logs unavailable for cleaned-up pods | Low | API returns job status fallback message |
| Cluster context mismatch | Medium | Cluster name from ServiceInfo mapped to K8s context |
