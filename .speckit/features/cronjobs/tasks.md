# Tasks — CronJobs

> Ordered task breakdown for the CronJobs management feature.

---

## Feature Name

`cronjobs`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Backend
- [x] Task 1.1: Ensure `ServiceInfo` seeding creates CronJob entries with Schedule/Image in notes field.
- [x] Task 1.2: Ensure `GET /api/services/cronjobs` endpoint filters by type "CronJob".
- [x] Task 1.3: Implement CronJob-specific log retrieval in `KubernetesLiveService.GetPodLogsAsync`:
  - Find latest Job owned by CronJob via ownerReferences.
  - Find Pods owned by that Job.
  - Read logs or return Job status fallback.

### Phase 2: Frontend Component
- [x] Task 2.1: Create `CronjobsComponent` with data fetching (type=CronJob).
- [x] Task 2.2: Implement table with columns: Status, Name, Namespace, Cluster, Environment, Schedule, Actions.
- [x] Task 2.3: Implement `parseSchedule(notes)` regex to extract CRON expression.
- [x] Task 2.4: Implement `parseImage(notes)` regex to extract container image.
- [x] Task 2.5: Implement `shortImage(image)` to truncate image path.
- [x] Task 2.6: Implement sortable columns with asc/desc toggle.
- [x] Task 2.7: Implement filter bar: search, cluster, namespace, environment, status dropdowns.
- [x] Task 2.8: Implement pagination (25/50/100 per page).
- [x] Task 2.9: Implement expandable inline log rows with horizontal scroll.
- [x] Task 2.10: Implement color-coded log line rendering (INFO=blue, ERROR=red, WARN=yellow, DEBUG=purple).
- [x] Task 2.11: Handle "pod cleaned up" case with Job status fallback message.
- [x] Task 2.12: Configure lazy-loaded route `/cronjobs`.

---

## Notes

- CronJob notes format: `Schedule: <cron>\nImage: <image>`.
- CronJob log retrieval chain: CronJob → Job (ownerReferences) → Pod → Logs.
- Job TTL may clean up pods; handler returns Job status in that case.
