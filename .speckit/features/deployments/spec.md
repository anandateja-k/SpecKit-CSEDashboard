# Spec — Deployments

> Feature specification for the cross-cluster Deployments listing page.

---

## Feature Name

`deployments`

## Summary

The Deployments feature provides a master view of all Kubernetes deployments across all monitored AKS clusters. Users can search, filter by status (Running/Failed), and inspect each deployment's namespace, cluster, image, replica health, and resource allocations. This is the primary view for deployment-level monitoring.

---

## User Stories

- **As a** DevOps engineer, **I want to** see all deployments across all clusters in one view, **so that** I can quickly identify failing or degraded deployments.
- **As a** developer, **I want to** search for my deployment by name, **so that** I can check its current status.
- **As a** platform engineer, **I want to** filter deployments by status (Running/Failed), **so that** I can focus on problematic deployments.

---

## Acceptance Criteria

- [x] AC-1: Deployments page lists all deployments across all clusters.
- [x] AC-2: Search box filters deployments by name, cluster name, or namespace name (real-time filtering).
- [x] AC-3: Status filter chips allow filtering by: All, Running, Failed.
- [x] AC-4: Each deployment row shows: name, cluster, namespace (badge), image (monospace, truncated), replica visual progress bar, CPU/Memory requests, status pill, last updated date.
- [x] AC-5: Replica column shows a visual bar representing readyReplicas / replicas ratio.
- [x] AC-6: Status pills are color-coded: green for Running, red for Failed.
- [x] AC-7: Loading state is displayed while data is being fetched.
- [x] AC-8: `trackBy` is used for performance optimization in the deployment list.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/deployments` | — | `DeploymentDto[]` | All deployments across all clusters |

### Response Model

```typescript
interface Deployment {
  id: string;
  name: string;
  namespaceName: string;
  clusterName: string;
  image: string;
  replicas: number;
  readyReplicas: number;
  status: string;
  cpuRequest: string;
  memoryRequest: string;
  cpuLimit: string;
  memoryLimit: string;
  podCount: number;
  pods: Pod[];
  createdAt: string;
  lastUpdatedAt: string;
}
```

---

## UI Behavior

- **Search Box:** Real-time text filtering across name, clusterName, namespaceName.
- **Status Chips:** Toggle-style chips for All / Running / Failed. Only one active at a time.
- **Deployment Table:** Full-width table with:
  - Deployment name with icon prefix.
  - Cluster name and namespace as styled badges.
  - Image displayed in monospace, truncated if too long.
  - Replica bar: colored progress bar (green if readyReplicas === replicas, yellow/red otherwise).
  - CPU & Memory request values.
  - Status pill with color.
  - Last updated date.
- **Loading State:** Spinner or skeleton while fetching.
- **Empty State:** Message when no deployments match the current filters.

---

## Edge Cases

- **No deployments found:** Display "No deployments" empty state.
- **All deployments filtered out:** Show "No deployments match your filters" message.
- **Zero replicas:** Progress bar shows 0/0; status reflects the actual K8s status.
- **Missing resource requests:** Display "-" or empty for null CPU/Memory fields.

---

## Dependencies

- Backend: `IDeploymentRepository.GetAllDeploymentsAsync()`.
- Backend: `GetAllDeploymentsQuery` + handler.
- Frontend: `DashboardService.getDeployments()`.

---

## Out of Scope

- Deployment creation, scaling, or rollback from the dashboard.
- Pod-level drill-down from the deployments page.
- Deployment history or revision tracking.
