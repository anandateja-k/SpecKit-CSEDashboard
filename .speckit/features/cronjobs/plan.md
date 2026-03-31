# Plan — CronJobs

> Implementation strategy for the CronJobs management feature.

---

## Feature Name

`cronjobs`

## Architecture Decisions

- CronJobs are stored as `ServiceInfo` entities with `Type = "CronJob"`. Schedule and image metadata embedded in the `notes` field.
- Frontend parses schedule and image from notes via regex, avoiding additional API calls.
- Pod log fetching for CronJobs uses a specialized path: the Kubernetes live service finds the latest Job owned by the CronJob, then gets pods from that Job.
- Log display uses inline horizontal expansion with color-coded log lines (same pattern as APIs and WebApps).

---

## Backend Implementation

### Domain Layer
- **Entity:** `ServiceInfo` (type = "CronJob"), `CronJobInfo` (for seeded data).
- **Interface:** `IServiceInfoRepository.GetServicesByTypeAsync("CronJob")`.

### Application Layer
- **Query:** Reuses `GetAllServicesQuery(Type: "CronJob")`.

### Infrastructure Layer
- **KubernetesLiveService.GetPodLogsAsync** with `type: "CronJob"`:
  1. List Jobs in namespace, find those owned by the CronJob (via ownerReferences).
  2. Get the latest Job by creation timestamp.
  3. Find Pods owned by that Job.
  4. Read logs from the first matching Pod.
  5. If Pod cleaned up, return Job status as fallback message.

### API Layer
- `GET /api/services/cronjobs` — filtered by type.
- `GET /api/kubernetes/logs?type=CronJob` — CronJob-specific log retrieval.

---

## Frontend Implementation

### Components
- **`CronjobsComponent`** (`/cronjobs`) — advanced table page.
  - Additional methods vs APIs/WebApps:
    - `parseSchedule(notes: string): string` — regex to extract "Schedule: <cron>" from notes.
    - `parseImage(notes: string): string` — regex to extract "Image: <image>" from notes.
    - `shortImage(image: string): string` — truncate to last path segment.
    - `formatLogLines(logs: string)` — parse log text into color-coded lines (error/warn/info/debug).

### Services
- `DashboardService.getCronJobs(env?): Observable<ServiceInfo[]>`
- `DashboardService.getPodLogs(name, ns, context, 'CronJob', tailLines): Observable<PodLogsResult>`

### Routing
- `/cronjobs` → lazy-loaded `CronjobsComponent`.

---

## Data Flow

```
Fetch CronJobs:
  ngOnInit → getCronJobs() → GET /api/services/cronjobs → parse notes for schedule/image → display

View logs (inline expand):
  Click expand arrow or "Logs" button → toggleLogs(cronjob)
  → fetchLogs(name, namespace, cluster, 'CronJob')
  → GET /api/kubernetes/logs?name&ns&context&type=CronJob
  → KubernetesLiveService finds Job → finds Pod → reads logs
  → formatLogLines() parses each line into color-coded level
  → Display inline with horizontal scroll and color coding
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| CronJob pods cleaned up by K8s TTL | Medium | API returns Job status as fallback; UI displays appropriate message |
| Notes field format varies | Low | Regex parsing gracefully handles missing schedule/image |
| Multiple Jobs for same CronJob | Low | Service selects the latest Job by creation timestamp |
