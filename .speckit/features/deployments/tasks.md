# Tasks — Deployments

> Ordered task breakdown for the Deployments listing feature.

---

## Feature Name

`deployments`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Domain & Data Layer
- [x] Task 1.1: Define `Deployment` entity with all fields (Id, Name, Image, Replicas, ReadyReplicas, Status, CPU/Memory, timestamps).
- [x] Task 1.2: Define `Pod` entity linked to Deployment.
- [x] Task 1.3: Add `GetAllDeploymentsAsync()` to `IDeploymentRepository`.

### Phase 2: Application Layer
- [x] Task 2.1: Create `DeploymentDto` with IMapFrom<Deployment>, custom mappings for NamespaceName and ClusterName.
- [x] Task 2.2: Create `GetAllDeploymentsQuery` (empty record).
- [x] Task 2.3: Implement `GetAllDeploymentsQueryHandler` — fetch all deployments, map to DTOs.

### Phase 3: Infrastructure Layer
- [x] Task 3.1: Implement `DeploymentRepository.GetAllDeploymentsAsync()` with Include(Namespace.Cluster) and Include(Pods).

### Phase 4: API Layer
- [x] Task 4.1: Create `DeploymentsController` with GET `/api/deployments`.

### Phase 5: Frontend
- [x] Task 5.1: Add `getDeployments()` method to `DashboardService`.
- [x] Task 5.2: Create `DeploymentsComponent` with data fetching on init.
- [x] Task 5.3: Implement search box with real-time text filtering.
- [x] Task 5.4: Implement status filter chips (All / Running / Failed).
- [x] Task 5.5: Implement deployment table with all columns (name, cluster, namespace, image, replicas, status, resources, date).
- [x] Task 5.6: Add replica visual progress bar.
- [x] Task 5.7: Add status pill with color coding.
- [x] Task 5.8: Add `trackBy` function for performance.
- [x] Task 5.9: Configure lazy-loaded route `/deployments`.

---

## Notes

- All filtering is client-side for instant responsiveness.
- ClusterName and NamespaceName are denormalized into the DTO for display convenience.
