# Tasks — Live Data

> Ordered task breakdown for the real-time Kubernetes data streaming feature.

---

## Feature Name

`live-data`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Backend — Kubernetes Live Service
- [x] Task 1.1: Implement `KubernetesLiveService` as singleton, loading kubeconfig from `~/.kube/config`.
- [x] Task 1.2: Implement `GetAvailableContextsAsync()` — parse kubeconfig for context names.
- [x] Task 1.3: Implement `GetCronJobsAsync(context?, namespace?)`:
  - Query BatchV1 API for CronJobs.
  - Map to `LiveCronJobResult` with schedule, suspended status, active jobs, images.
  - Support optional context and namespace parameters.
- [x] Task 1.4: Implement `GetServicesAsync(context?, namespace?)`:
  - Query CoreV1 API for Services.
  - Map to `LiveServiceResult` with type, cluster IP, external IP, port mappings.
  - Support optional context and namespace parameters.
- [x] Task 1.5: Register `KubernetesLiveService` as singleton in DI.

### Phase 2: Backend — API Endpoints
- [x] Task 2.1: Create `KubernetesController` with route prefix `/api/kubernetes`.
- [x] Task 2.2: Implement `GET /api/kubernetes/contexts`.
- [x] Task 2.3: Implement `GET /api/kubernetes/cronjobs` with optional context and namespace query params.
- [x] Task 2.4: Implement `GET /api/kubernetes/services` with optional context and namespace query params.

### Phase 3: Frontend — Models & Service
- [x] Task 3.1: Define `LiveCronJob` interface (name, namespace, cluster, schedule, isSuspended, activeJobs, lastScheduleTime, createdAt, images).
- [x] Task 3.2: Define `LiveService` interface (name, namespace, cluster, type, clusterIP, externalIP, ports, createdAt).
- [x] Task 3.3: Add `getK8sContexts()`, `getLiveCronJobs()`, `getLiveServices()` to `DashboardService`.

### Phase 4: Frontend — Component Structure
- [x] Task 4.1: Create `LiveDataComponent` with context selector dropdown.
- [x] Task 4.2: Implement namespace filter input.
- [x] Task 4.3: Implement search by name input.
- [x] Task 4.4: Implement tab navigation: CronJobs (default) and Services/APIs.

### Phase 5: Frontend — CronJobs Table
- [x] Task 5.1: Implement CronJobs table with columns: Name, Namespace, Cluster, Schedule, Suspended, Active Jobs, Last Scheduled, Age, Images.
- [x] Task 5.2: Display schedule in `<code>` styled element.
- [x] Task 5.3: Display suspended status as badge.
- [x] Task 5.4: Implement `getAge(date)` utility for human-readable duration.
- [x] Task 5.5: Implement `getImageShort(image)` for truncated image display.

### Phase 6: Frontend — Services Table
- [x] Task 6.1: Implement Services table with columns: Name, Namespace, Cluster, Service Type, Cluster IP, External IP, Ports, Age.
- [x] Task 6.2: Display IPs in `<code>` styled elements.
- [x] Task 6.3: Display ports as comma-separated list.

### Phase 7: Frontend — Auto-Refresh & Lifecycle
- [x] Task 7.1: Implement `loadData()` using `forkJoin()` for parallel CronJob + Service fetch.
- [x] Task 7.2: Implement 30-second auto-refresh via `setInterval` in `ngOnInit`.
- [x] Task 7.3: Implement manual refresh button with spinning icon animation.
- [x] Task 7.4: Display "Last refreshed" timestamp.
- [x] Task 7.5: Clear interval and unsubscribe in `ngOnDestroy`.
- [x] Task 7.6: Implement `trackByName` for performance optimization.

### Phase 8: Frontend — States
- [x] Task 8.1: Implement loading spinner during data fetch.
- [x] Task 8.2: Implement error banner for connection failures.
- [x] Task 8.3: Implement "No results" empty state with icon and message.
- [x] Task 8.4: Configure lazy-loaded route `/live`.

---

## Notes

- Live data queries the Kubernetes API directly — not the seeded database.
- Auto-refresh preserves filter state across refreshes.
- `forkJoin` ensures both CronJob and Service data arrive before rendering.
- The KubernetesLiveService is a singleton; kubeconfig is loaded once at startup.
