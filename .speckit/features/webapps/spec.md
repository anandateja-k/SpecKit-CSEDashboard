# Spec — Web Apps

> Feature specification for the Web Apps listing page with logs and detail panel.

---

## Feature Name

`webapps`

## Summary

The Web Apps feature provides a dedicated view for all registered web applications across environments. It features an advanced table with sorting, filtering, pagination, expandable pod log rows, and a detail panel for full service metadata. Users can open the app URL directly, view deployment logs, and filter by cluster, namespace, environment, and status.

---

## User Stories

- **As a** developer, **I want to** see all deployed web applications with their live URLs, **so that** I can quickly access running apps.
- **As a** DevOps engineer, **I want to** view pod logs for a web app, **so that** I can troubleshoot runtime issues.
- **As a** team lead, **I want to** filter web apps by environment and cluster, **so that** I can audit deployments across environments.

---

## Acceptance Criteria

- [x] AC-1: Table displays web apps with columns: Status dot, Name, Namespace (badge), Cluster, Environment (colored badge), App URL (truncated), and Action buttons.
- [x] AC-2: Sortable columns (Name, Namespace, Cluster) with ascending/descending toggle icons.
- [x] AC-3: Filters: search by name, cluster dropdown, namespace dropdown, environment dropdown, status (Active/Inactive) dropdown.
- [x] AC-4: Pagination with selectable page sizes (25/50/100).
- [x] AC-5: Expandable rows show pod logs inline with horizontal scroll and color-coded log levels (INFO=blue, ERROR=red, WARN=yellow, DEBUG=purple). Pod name, container, status, restart count, and refresh button displayed.
- [x] AC-6: Detail panel (modal) shows full web app metadata: type, cluster, namespace, environment, status, description, notes, app URL link, created date, and quick links.
- [x] AC-7: "Open App" action launches the app URL in a new browser tab.
- [x] AC-8: Cluster names are shortened (e.g., "inmar-finance-nonprod" → "nonprod").

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/services/webapps` | `?environment` | `ServiceInfoDto[]` | Web apps only |
| GET | `/api/kubernetes/logs` | `name, ns, context, type?, tailLines?` | `PodLogsResult` | Pod logs |

### Models

```typescript
// ServiceInfo model used (type === "WebApp")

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

- **Table Layout:** Full-width table with fixed column widths.
- **Sorting:** Click column header → asc; click again → desc; arrow icon shows direction.
- **App URL:** First 40 characters shown with ellipsis; full URL on hover.
- **Expandable Logs:** Click expand arrow → inline row with color-coded log lines and horizontal scroll. Refresh button reloads logs.
- **Detail Panel:** Slide-in panel/modal on "Info" button click.
- **Pagination:** Page navigation at bottom with page numbers and prev/next buttons.

---

## Edge Cases

- **No web apps found:** Show "No web apps" empty state.
- **App URL missing:** No link shown for that row.
- **Pod logs unavailable:** Display "No logs available" or job status message.
- **Large log output:** Horizontal scrollbar within the log panel; vertical scroll for many lines (max 500px height).

---

## Dependencies

- Backend: `IServiceInfoRepository.GetServicesByTypeAsync("WebApp")`.
- Backend: `IKubernetesLiveService.GetPodLogsAsync()`.
- Frontend: `DashboardService.getServices()` (filtered type=WebApp), `getPodLogs()`.

---

## Out of Scope

- Web app deployment or scaling.
- Health check execution (URL is a link only).
- Real-time log streaming (WebSocket).
