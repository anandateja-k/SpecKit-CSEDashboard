# Spec — Clusters Management

> Feature specification for the Clusters listing and detail pages.

---

## Feature Name

`clusters-management`

## Summary

The Clusters feature provides visibility into all Azure Kubernetes Service (AKS) clusters monitored by the dashboard. Users can view a list of all clusters with key metrics, then drill into a specific cluster to see its deployments, namespaces, and resource utilization. Cluster data is seeded from live Kubernetes contexts on application startup.

---

## User Stories

- **As a** DevOps engineer, **I want to** see all AKS clusters in one view, **so that** I can monitor our entire Kubernetes infrastructure.
- **As a** DevOps engineer, **I want to** view a specific cluster's details and its deployments, **so that** I can troubleshoot issues within a cluster.
- **As a** platform engineer, **I want to** see node counts, namespace counts, and deployment counts per cluster, **so that** I can assess resource utilization.

---

## Acceptance Criteria

- [x] AC-1: Clusters list page displays all clusters with name, region, K8s version, status, and mini statistics (nodes, namespaces, deployments, pods).
- [x] AC-2: Each cluster row is clickable and navigates to `/clusters/:id`.
- [x] AC-3: Cluster detail page shows a header with cluster metadata (name, region, resource group, K8s version).
- [x] AC-4: Cluster detail page displays 4 stat cards: Nodes, Namespaces, Deployments, Pods.
- [x] AC-5: Cluster detail page shows a table of all deployments within that cluster, including name, namespace, image, replicas, status, and last updated.
- [x] AC-6: Status badges are color-coded (green for Running, red for Failed).
- [x] AC-7: A "Back to Clusters" link navigates back to the clusters list.
- [x] AC-8: Loading and error states are handled gracefully on both pages.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/clusters` | — | `ClusterDto[]` | All clusters with counts |
| GET | `/api/clusters/{id}` | `id: Guid` | `ClusterDto` | Single cluster with full details |
| GET | `/api/clusters/{id}/deployments` | `id: Guid` | `DeploymentDto[]` | Deployments in a cluster |

### Response Models

```typescript
interface Cluster {
  id: string;
  name: string;
  resourceGroup: string;
  subscriptionId: string;
  region: string;
  kubernetesVersion: string;
  status: string;
  nodeCount: number;
  lastSyncedAt: string;
  namespaceCount: number;
  deploymentCount: number;
  podCount: number;
}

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
  createdAt: string;
  lastUpdatedAt: string;
}
```

---

## UI Behavior

### Clusters List (`/clusters`)
- Cluster rows with icon, name, region, resource group, K8s version on the left.
- Mini stats (Nodes, Namespaces, Deployments, Pods) in the middle.
- Status badge and navigation arrow on the right.
- Entire row is clickable.

### Cluster Detail (`/clusters/:id`)
- Back navigation link at the top.
- Cluster header with name, region, resource group, K8s version.
- 4 stat cards in a row.
- Deployments table with columns: Name, Namespace, Image, Replicas, Status, Last Updated.
- Image column uses monospace font and truncates long values.

---

## Edge Cases

- **Cluster not found:** API returns 404; display "Cluster not found" message.
- **No deployments in cluster:** Show empty table with "No deployments" message.
- **Cluster with zero nodes:** Stat card displays 0.

---

## Dependencies

- Backend: `IClusterRepository`, `IDeploymentRepository`.
- Backend: `GetAllClustersQuery`, `GetClusterByIdQuery`, `GetDeploymentsByClusterQuery`.
- Frontend: `DashboardService.getClusters()`, `getClusterById()`, `getClusterDeployments()`.
- Data: `DataSeederHostedService` populates clusters from kubeconfig on startup.

---

## Out of Scope

- Cluster creation, modification, or deletion from the dashboard.
- Real-time node health monitoring.
- Cluster scaling operations.
