# Plan — Live Data

> Implementation strategy for the real-time Kubernetes data streaming feature.

---

## Feature Name

`live-data`

## Architecture Decisions

- **Live queries, not cached data:** This feature hits the Kubernetes API directly via `KubernetesLiveService`, not the database. This provides real-time state but depends on cluster accessibility.
- **HTTP polling (30s interval):** Auto-refresh is implemented via `setInterval`. WebSocket was considered but not implemented for simplicity.
- **Parallel data fetch:** Both CronJobs and Services are fetched in parallel via `forkJoin()` for efficiency.
- **Client-side filtering:** Search and namespace filtering applied locally on the full dataset.
- **Singleton K8s service:** `KubernetesLiveService` loads kubeconfig once at startup and reuses the configuration.

---

## Backend Implementation

### Domain Layer
- No domain entities — this feature queries live K8s API, not the database.

### Infrastructure Layer
- **KubernetesLiveService** (singleton):
  - `GetAvailableContextsAsync()`: Reads kubeconfig, returns context names.
  - `GetCronJobsAsync(context?, namespace?)`: Queries K8s BatchV1 API for CronJobs. Returns name, schedule, suspended status, active jobs, last schedule time, container images.
  - `GetServicesAsync(context?, namespace?)`: Queries K8s CoreV1 API for Services. Returns name, type, cluster IP, external IP, ports with port mapping.
  - Uses `KubernetesClientConfiguration.BuildConfigFromConfigFile` with specific context.
  - Filters for "nonprod" contexts by default from configured cluster list.

### API Layer
- **Controller:** `KubernetesController` at `/api/kubernetes`.
- `GET /api/kubernetes/contexts` — returns available context names.
- `GET /api/kubernetes/cronjobs?context&namespace` — live CronJobs.
- `GET /api/kubernetes/services?context&namespace` — live Services.

---

## Frontend Implementation

### Components
- **`LiveDataComponent`** (`/live`) — real-time monitoring page.
  - **State:** `contexts[]`, `selectedContext`, `cronjobs[]`, `services[]`, `filteredCronjobs[]`, `filteredServices[]`, `namespaceFilter`, `searchTerm`, `activeTab`, `loading`, `error`, `lastRefresh`, `refreshInterval`.
  - **Methods:**
    - `loadData()`: Fetches cronjobs + services via `forkJoin()`, applies filters.
    - `applyFilters()`: Filters both datasets by namespace and search.
    - `getAge(dateStr)`: Converts ISO date to "1d 5h 30m" human-readable format.
    - `getImageShort(image)`: Extracts last segment of container image path.
    - `setTab(tab)`: Switches between CronJobs and Services tabs.
    - `trackByName(item)`: TrackBy function for performance.
  - **Lifecycle:**
    - `ngOnInit()`: Fetch contexts, load initial data, start 30s auto-refresh interval.
    - `ngOnDestroy()`: Clear interval, unsubscribe from pending requests.

### Services
- `DashboardService.getK8sContexts(): Observable<string[]>`
- `DashboardService.getLiveCronJobs(context?, ns?): Observable<LiveCronJob[]>`
- `DashboardService.getLiveServices(context?, ns?): Observable<LiveService[]>`

### Routing
- `/live` → lazy-loaded `LiveDataComponent`.

---

## Data Flow

```
Initial Load:
  ngOnInit()
  → getK8sContexts() → populate context dropdown
  → loadData()
    → forkJoin(getLiveCronJobs(context, ns), getLiveServices(context, ns))
    → GET /api/kubernetes/cronjobs + GET /api/kubernetes/services (parallel)
    → KubernetesLiveService queries K8s API directly
    → Returns LiveCronJob[] + LiveService[]
    → applyFilters() → render active tab

Auto-Refresh:
  setInterval(30000)
  → loadData() → same flow as above
  → Update lastRefresh timestamp

Context Change:
  User selects context → loadData() with new context → refresh both tabs

Filter:
  User types namespace/search → applyFilters() → re-filter local data
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| K8s cluster unreachable | High | Error banner displayed; auto-refresh continues to retry |
| kubeconfig not available on server | High | Service returns empty contexts; UI shows error state |
| Auto-refresh causes excessive K8s API calls | Medium | 30s interval is conservative; only active tab data is displayed |
| Memory leak from interval/subscriptions | Medium | ngOnDestroy clears interval and unsubscribes |
| Large number of services/cronjobs | Low | Client-side filtering is fast for typical K8s cluster sizes |
