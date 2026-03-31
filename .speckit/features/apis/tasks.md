# Tasks — APIs

> Ordered task breakdown for the APIs listing feature.

---

## Feature Name

`apis`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Backend
- [x] Task 1.1: Ensure `GET /api/services/apis` endpoint filters by type "API" with optional environment parameter.
- [x] Task 1.2: Ensure `GET /api/kubernetes/logs` endpoint supports Deployment type pod log retrieval (find pods by name prefix).
- [x] Task 1.3: Ensure ServiceInfo entries for APIs are seeded with Swagger URLs and Health Check URLs.

### Phase 2: Frontend — Table Structure
- [x] Task 2.1: Create `ApisComponent` with data fetching on init.
- [x] Task 2.2: Implement table with columns: Status dot, Name, Namespace, Cluster, Environment, Swagger link, Health link, URL, Actions.
- [x] Task 2.3: Implement sortable column headers (Name, Namespace, Cluster) with direction icons.
- [x] Task 2.4: Implement `sort(field)`, `sortIcon(field)`, `sortData()` methods.

### Phase 3: Frontend — Filtering & Pagination
- [x] Task 3.1: Implement filter bar with text search input.
- [x] Task 3.2: Add cluster dropdown filter (populated from unique cluster names).
- [x] Task 3.3: Add namespace dropdown filter (populated from unique namespaces).
- [x] Task 3.4: Add environment dropdown filter (Production, QA, Staging, Development).
- [x] Task 3.5: Add status dropdown filter (Active, Inactive).
- [x] Task 3.6: Implement `applyFilters()` combining all filter constraints.
- [x] Task 3.7: Implement pagination with page size selector (25/50/100) and page navigation.

### Phase 4: Frontend — Expandable Logs
- [x] Task 4.1: Implement expandable row toggle with expand/collapse arrow.
- [x] Task 4.2: Implement `fetchLogs(api)` — call `getPodLogs()` with api name, namespace, cluster context.
- [x] Task 4.3: Display pod name, container, status, restart count in expanded row.
- [x] Task 4.4: Display color-coded log lines with horizontal scroll (INFO=blue, ERROR=red, WARN=yellow, DEBUG=purple).
- [x] Task 4.5: Add refresh button to re-fetch logs.

### Phase 5: Frontend — Detail Panel
- [x] Task 5.1: Implement detail panel/modal on "Info" button click.
- [x] Task 5.2: Display full metadata: Type, Cluster, Namespace, Environment, Status, Description, Notes, Created date.
- [x] Task 5.3: Add quick links: Swagger, Health, URL, Repository, Azure DevOps Pipeline.
- [x] Task 5.4: Add close button for detail panel.

### Phase 6: Frontend — Utilities & Routing
- [x] Task 6.1: Implement `shortCluster(name)` to remove "inmar-finance-" prefix.
- [x] Task 6.2: Conditionally hide Swagger/Health/URL links when URLs are null.
- [x] Task 6.3: Configure lazy-loaded route `/apis`.

---

## Notes

- APIs component is the most feature-rich table page and serves as the reference implementation for CronJobs and WebApps.
- Pod log retrieval for Deployments: find pods by name prefix match in the target namespace.
- External links (Swagger, Health, URL) open in new tabs via `target="_blank"`.
