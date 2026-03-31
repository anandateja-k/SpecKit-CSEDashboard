# Tasks — Clusters Management

> Ordered task breakdown for the Clusters listing and detail pages.

---

## Feature Name

`clusters-management`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Domain & Data Layer
- [x] Task 1.1: Define `KubernetesCluster` entity with Id, Name, Region, ResourceGroup, SubscriptionId, KubernetesVersion, Status, NodeCount, LastSyncedAt, and Namespaces collection.
- [x] Task 1.2: Define `Namespace` entity with Id, Name, ClusterId FK, Status, Deployments, and CronJobs collections.
- [x] Task 1.3: Define `Deployment` entity with Id, Name, NamespaceId FK, Image, Replicas, ReadyReplicas, Status, resource fields, and Pods collection.
- [x] Task 1.4: Define `IClusterRepository` interface with GetAllClustersAsync, GetClusterByIdAsync, GetClusterWithDetailsAsync.
- [x] Task 1.5: Define `IDeploymentRepository` interface with GetDeploymentsByClusterAsync.

### Phase 2: Application Layer
- [x] Task 2.1: Create `ClusterDto` with IMapFrom<KubernetesCluster> and custom mappings for computed counts.
- [x] Task 2.2: Create `DeploymentDto` with IMapFrom<Deployment> and NamespaceName, ClusterName navigations.
- [x] Task 2.3: Implement `GetAllClustersQuery` + `GetAllClustersQueryHandler`.
- [x] Task 2.4: Implement `GetClusterByIdQuery(Guid Id)` + `GetClusterByIdQueryHandler`.
- [x] Task 2.5: Implement `GetDeploymentsByClusterQuery(Guid ClusterId)` + handler.

### Phase 3: Infrastructure Layer
- [x] Task 3.1: Implement `ClusterRepository` with Include chains for Namespaces → Deployments → Pods.
- [x] Task 3.2: Implement `DeploymentRepository.GetDeploymentsByClusterAsync` with namespace-to-cluster join.
- [x] Task 3.3: Configure EF Core relationships for Cluster → Namespace (cascade delete).

### Phase 4: API Layer
- [x] Task 4.1: Create `ClustersController` with route prefix `/api/clusters`.
- [x] Task 4.2: Implement GET `/api/clusters` endpoint.
- [x] Task 4.3: Implement GET `/api/clusters/{id}` endpoint with 404 handling.
- [x] Task 4.4: Implement GET `/api/clusters/{id}/deployments` endpoint.

### Phase 5: Frontend — Clusters List
- [x] Task 5.1: Add `getClusters()`, `getClusterById()`, `getClusterDeployments()` to `DashboardService`.
- [x] Task 5.2: Create `ClustersComponent` with cluster fetching in ngOnInit.
- [x] Task 5.3: Implement cluster row layout (icon, name, region, resource group, K8s version).
- [x] Task 5.4: Add mini stats display (nodes, namespaces, deployments, pods).
- [x] Task 5.5: Add status badge with color coding.
- [x] Task 5.6: Add click handler for row navigation to `/clusters/:id`.
- [x] Task 5.7: Configure lazy-loaded route `/clusters` → ClustersComponent.

### Phase 6: Frontend — Cluster Detail
- [x] Task 6.1: Create `ClusterDetailComponent` reading `:id` from route params.
- [x] Task 6.2: Fetch cluster details and deployments on init.
- [x] Task 6.3: Implement cluster header with metadata.
- [x] Task 6.4: Add 4 stat cards (Nodes, Namespaces, Deployments, Pods).
- [x] Task 6.5: Implement deployments table with all columns.
- [x] Task 6.6: Add "Back to Clusters" navigation link.
- [x] Task 6.7: Add status badge styling (green/red).
- [x] Task 6.8: Configure lazy-loaded route `/clusters/:id` → ClusterDetailComponent.

### Phase 7: Data Seeding
- [x] Task 7.1: Implement `DataSeederHostedService` to discover clusters from kubeconfig.
- [x] Task 7.2: Seed namespaces, deployments, pods, and cronjobs per cluster.
- [x] Task 7.3: Filter out system namespaces (kube-system, kube-public, etc.).

---

## Notes

- Cluster data comes from the data seeder on startup; no manual cluster creation endpoint exists.
- Computed counts (NamespaceCount, DeploymentCount, PodCount) are calculated in AutoMapper profiles from navigation properties.
