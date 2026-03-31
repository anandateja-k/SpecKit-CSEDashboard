# Spec — APIs

> Feature specification for the APIs listing page with Swagger integration and log viewing.

---

## Feature Name

`apis`

## Summary

The APIs feature provides a detailed listing of all registered API services with advanced table capabilities: sortable columns, multi-filter bar, pagination, expandable pod logs, and a detail panel. Each API row provides direct links to Swagger documentation, health check endpoints, and the API base URL. This is the primary view for API service discovery and monitoring.

---

## User Stories

- **As a** developer, **I want to** find an API's Swagger URL, **so that** I can explore its endpoints and test requests.
- **As a** DevOps engineer, **I want to** view pod logs for an API deployment, **so that** I can troubleshoot errors.
- **As a** QA engineer, **I want to** filter APIs by environment, **so that** I can find the QA instance of a specific service.
- **As a** team lead, **I want to** see the health check status of all APIs, **so that** I can identify unhealthy services.

---

## Acceptance Criteria

- [x] AC-1: Table displays APIs with: Status dot, Name, Namespace (badge), Cluster, Environment (colored badge), Swagger link, Health check link, API URL, and Action buttons (Info, Logs).
- [x] AC-2: Columns sortable by Name, Namespace, Cluster with asc/desc toggle and direction icon (↑↓↕).
- [x] AC-3: Filter bar includes: text search, cluster dropdown, namespace dropdown, environment dropdown, status (Active/Inactive) dropdown.
- [x] AC-4: Pagination with selectable page sizes (25/50/100) and page navigation.
- [x] AC-5: Expandable rows display pod logs inline horizontally with scrollbar. Log lines are color-coded: blue for INFO, red for ERROR, yellow for WARNING, purple for DEBUG.
- [x] AC-6: Detail panel shows full metadata: Type, Cluster, Namespace, Environment, Status, Description, Notes, Created date, and quick links to Swagger/Health/URL/Repository/Pipeline.
- [x] AC-7: Swagger, Health Check, and URL links open in new browser tabs.
- [x] AC-8: Cluster names shortened using `shortCluster()` (removes "inmar-finance-" prefix).

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/services/apis` | `?environment` | `ServiceInfoDto[]` | APIs only |
| GET | `/api/kubernetes/logs` | `name, ns, context, type?, tailLines?` | `PodLogsResult` | Pod logs for deployment |

### Models

```typescript
// ServiceInfo model used (type === "API")        

interface PodLogsResult {
  podName: string;
  containerName: string;
  logs: string;
  startTime: string | null;
  status: string;
  restartCount: number;
}
```

---

## UI Behavior

- **Sorting:** Click column header to sort ascending; click again for descending. Arrow icons: ↑ (asc), ↓ (desc), ↕ (unsorted).
- **Filter Bar:** All filters applied simultaneously. Search is client-side on name. Dropdowns filter by exact match.
- **Swagger Link:** Button with external link icon; opens Swagger URL in new tab.
- **Health Check Link:** Button with health icon; opens health endpoint in new tab.
- **Expandable Logs:** Click expand arrow on a row to toggle inline log display. Logs fetched on first expand. Refresh button re-fetches.
- **Detail Panel:** Modal/slide-in on "Info" button click showing full service metadata with all external links.
- **Pagination:** Bottom bar with page numbers, prev/next buttons, and page size selector.

---

## Edge Cases

- **No APIs found:** Display "No APIs" empty state.
- **Missing Swagger URL:** Swagger button hidden for that row.
- **Missing Health URL:** Health button hidden for that row.
- **API failure on log fetch:** Display error message in expandable row.
- **Very long log output:** Horizontal scrollbar within the log panel; vertical scroll for many lines (max 500px height).

---

## Dependencies

- Backend: `IServiceInfoRepository.GetServicesByTypeAsync("API")`.
- Backend: `IKubernetesLiveService.GetPodLogsAsync()` for deployment pod logs.
- Frontend: `DashboardService.getApis()`, `getPodLogs()`.

---

## Out of Scope

- Inline API testing or request builder.
- Health check execution and result display.
- API version management.
