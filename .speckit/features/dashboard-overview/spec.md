# Spec — Dashboard Overview

> Feature specification for the main Dashboard overview page.

---

## Feature Name

`dashboard-overview`

## Summary

The Dashboard Overview is the landing page of the InmarCSE-Dashboard application. It provides a high-level summary of the entire Kubernetes infrastructure — total clusters, namespaces, deployments, pods, CronJobs, and APIs — along with health metrics and per-environment breakdowns. It gives operators immediate visibility into the state of all monitored AKS clusters.

---

## User Stories

- **As a** DevOps engineer, **I want to** see a consolidated overview of all AKS clusters, **so that** I can quickly assess the health of our infrastructure.
- **As a** team lead, **I want to** see environment-level summaries (Dev, QA, Staging, Production), **so that** I can identify which environments have issues.
- **As an** operator, **I want to** click on a cluster card to navigate to its details, **so that** I can drill down into specific cluster problems.

---

## Acceptance Criteria

- [x] AC-1: Dashboard displays 6 stat cards: Total Clusters, Total Namespaces, Total Deployments, Total Pods, Healthy Deployments, Unhealthy Deployments.
- [x] AC-2: Each cluster is rendered as a card showing name, status, region, K8s version, node count, namespace count, deployment count, and pod count.
- [x] AC-3: Clicking a cluster card navigates to `/clusters/:id`.
- [x] AC-4: Environment summaries show API, CronJob, and WebApp counts per environment with health indicators.
- [x] AC-5: A loading skeleton is shown while data is being fetched.
- [x] AC-6: On API failure, a user-friendly error message with a "Retry" button is displayed.
- [x] AC-7: The page auto-loads data on initialization via `ngOnInit`.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/dashboard/summary` | — | `DashboardSummaryDto` | Aggregated dashboard statistics |

### Response Model — `DashboardSummaryDto`

```typescript
interface DashboardSummary {
  totalClusters: number;
  totalNamespaces: number;
  totalDeployments: number;
  totalPods: number;
  totalCronJobs: number;
  totalApis: number;
  healthyDeployments: number;
  unhealthyDeployments: number;
  runningPods: number;
  failedPods: number;
  clusters: Cluster[];
  environmentSummaries: EnvironmentSummary[];
}

interface EnvironmentSummary {
  environment: string;
  apiCount: number;
  cronJobCount: number;
  webAppCount: number;
  healthyCount: number;
  unhealthyCount: number;
}
```

---

## UI Behavior

- **Stats Grid:** 6 `stat-card` components arranged in a responsive grid. Colors: Plum, Teal, Sunset, Goldenrod, Success, Danger.
- **Cluster Cards:** Grid of cards with status indicator dot (green = Running, red = otherwise). Each card is clickable and navigates to cluster detail.
- **Environment Summary:** Horizontal bar charts showing proportional distribution of API/CronJob/WebApp counts per environment.
- **Loading State:** Skeleton placeholder cards shown during data fetch.
- **Error State:** Centered error icon + "Unable to load dashboard data" message + "Retry" button that re-calls `loadData()`.

---

## Edge Cases

- **No clusters found:** Display empty state with "No clusters available" message.
- **API failure:** Show error state with retry button; do not crash the page.
- **Zero counts:** Stat cards display `0` gracefully.
- **Slow API response:** Skeleton loader remains visible until response arrives.

---

## Dependencies

- Backend: `GetDashboardSummaryQuery` handler in Application layer.
- Backend: `IClusterRepository`, `IServiceInfoRepository` for aggregation.
- Frontend: `DashboardService.getDashboardSummary()`.
- Shared: `StatCardComponent` for KPI display.

---

## Out of Scope

- Real-time WebSocket streaming (uses HTTP polling via manual refresh).
- Historical trend data or time-series charts.
- Dashboard customization or widget rearrangement.
