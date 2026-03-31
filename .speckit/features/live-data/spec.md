# Spec — Live Data

> Feature specification for the real-time Kubernetes data streaming page.

---

## Feature Name

`live-data`

## Summary

The Live Data feature provides real-time visibility into Kubernetes cluster state by querying the Kubernetes API directly (not the database). Users can select a cluster context, filter by namespace, and view live CronJobs and Services/APIs in a tabbed interface. Data auto-refreshes every 30 seconds and can be manually refreshed. This is the operational view for real-time cluster monitoring.

---

## User Stories

- **As a** DevOps engineer, **I want to** see the real-time state of CronJobs in a cluster, **so that** I can verify jobs are running on schedule.
- **As a** platform engineer, **I want to** see all Kubernetes Services with their IPs and ports, **so that** I can troubleshoot networking issues.
- **As an** operator, **I want to** switch between cluster contexts, **so that** I can monitor multiple clusters.
- **As a** developer, **I want to** see auto-refreshed data, **so that** I get near real-time updates without manual page reloads.

---

## Acceptance Criteria

- [x] AC-1: Cluster context selector dropdown populated from available kubeconfig contexts.
- [x] AC-2: Namespace filter text input to filter by namespace.
- [x] AC-3: Search by name text input for searching across all items.
- [x] AC-4: Tab navigation: CronJobs tab and Services/APIs tab.
- [x] AC-5: **CronJobs table** shows: Name, Namespace, Cluster, Schedule (`<code>`), Suspended (badge), Active Jobs count, Last Scheduled time, Age (human-readable), Container Images (truncated).
- [x] AC-6: **Services table** shows: Name, Namespace, Cluster, Service Type (ClusterIP/LoadBalancer/NodePort), Cluster IP (`<code>`), External IP (`<code>`), Ports list, Age.
- [x] AC-7: Auto-refresh every 30 seconds with a spinning refresh icon.
- [x] AC-8: Manual refresh button triggers immediate data reload.
- [x] AC-9: Last refresh timestamp displayed.
- [x] AC-10: Loading spinner shown during data fetch.
- [x] AC-11: Error banner displayed on connection failure.
- [x] AC-12: "No results" state shown when no items match filters.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/kubernetes/contexts` | — | `string[]` | Available kubeconfig contexts |
| GET | `/api/kubernetes/cronjobs` | `?context&namespace` | `LiveCronJob[]` | Real-time CronJobs |
| GET | `/api/kubernetes/services` | `?context&namespace` | `LiveService[]` | Real-time K8s Services |

### Models

```typescript
interface LiveCronJob {
  name: string;
  namespace: string;
  cluster: string;
  schedule: string;        // "*/5 * * * *"
  isSuspended: boolean;
  activeJobs: number;
  lastScheduleTime: string | null;
  createdAt: string;
  images: string[];
}

interface LiveService {
  name: string;
  namespace: string;
  cluster: string;
  type: string;            // "ClusterIP" | "LoadBalancer" | "NodePort"
  clusterIP: string;
  externalIP: string;
  ports: string[];          // ["80:30000/TCP", "443/TCP"]
  createdAt: string;
}
```

---

## UI Behavior

- **Context Selector:** Dropdown at the top. Changing context triggers data reload.
- **Filters:** Namespace and search inputs. Applied client-side on fetched data.
- **Tabs:** CronJobs (default) and Services/APIs. Switching tabs shows the relevant table.
- **Auto-Refresh:** `setInterval` at 30s interval in `ngOnInit`. Cleared in `ngOnDestroy`.
- **Manual Refresh:** Button with spinning icon animation. Triggers immediate `loadData()`.
- **Last Refresh:** Timestamp shows "Last refreshed: 11:30:05 AM" format.
- **Age Column:** Calculated as human-readable duration: "1d 5h 30m" format from creation timestamp.
- **Images Column:** Last path segment shown, truncated. Full image shown on hover.
- **Loading:** Spinner overlay while fetching from K8s API.
- **Error:** Red banner at top of table area with error message.

---

## Edge Cases

- **No kubeconfig available:** Empty context list; display error message.
- **Cluster unreachable:** API returns error; display error banner with context name.
- **No CronJobs/Services in namespace:** Show "No results" empty state.
- **Auto-refresh during active filter:** Preserves filter state, re-applies after data load.
- **Component destroyed during pending request:** Subscription cleaned up in `ngOnDestroy`.

---

## Dependencies

- Backend: `IKubernetesLiveService` with `GetAvailableContextsAsync()`, `GetCronJobsAsync()`, `GetServicesAsync()`.
- Backend: `KubernetesController` endpoints under `/api/kubernetes/`.
- Frontend: `DashboardService.getK8sContexts()`, `getLiveCronJobs()`, `getLiveServices()`.
- System: Valid kubeconfig at `~/.kube/config` with accessible cluster contexts.

---

## Out of Scope

- Real-time WebSocket streaming (uses HTTP polling).
- Pod management (restart, delete) from the live data view.
- Log viewing from the live data page (available on APIs/CronJobs pages).
- Historical data comparison.
