# Tasks — Web Apps

> Ordered task breakdown for the Web Apps listing feature.

---

## Feature Name

`webapps`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Backend (Shared Infrastructure)
- [x] Task 1.1: Ensure `IServiceInfoRepository.GetServicesByTypeAsync("WebApp")` is implemented.
- [x] Task 1.2: Ensure `GET /api/services/webapps` endpoint exists in ServicesController.
- [x] Task 1.3: Ensure `GET /api/kubernetes/logs` endpoint supports WebApp pod log retrieval.

### Phase 2: Frontend Component
- [x] Task 2.1: Create `WebappsComponent` with data fetching on init (type=WebApp).
- [x] Task 2.2: Implement advanced table with columns: Status dot, Name, Namespace, Cluster, Environment, App URL, Actions.
- [x] Task 2.3: Implement sortable column headers with asc/desc toggle.
- [x] Task 2.4: Implement filter bar: search, cluster dropdown, namespace dropdown, environment dropdown, status dropdown.
- [x] Task 2.5: Implement pagination with configurable page sizes (25/50/100).
- [x] Task 2.6: Implement expandable log rows with pod name, container, status, restart count, log text, and refresh.
- [x] Task 2.7: Implement detail panel/modal with full web app metadata and action links.
- [x] Task 2.8: Add app URL truncation (first 40 chars) and "Open App" new-tab action.
- [x] Task 2.9: Add `shortCluster()` utility to clean cluster names.
- [x] Task 2.10: Configure lazy-loaded route `/webapps`.

---

## Notes

- WebApps component follows the same pattern as APIs and CronJobs components.
- Sorting, filtering, and pagination are all client-side.
- App URLs may be null; conditional display required.
