# Spec — CronJobs

> Feature specification for the CronJobs management page with schedule parsing and log viewing.

---

## Feature Name

`cronjobs`

## Summary

The CronJobs feature provides a dedicated view for all registered Kubernetes CronJobs. It extends the standard service table with schedule display (CRON expression), suspended status, container image, and a specialized log viewer for the last CronJob run. Schedule and image data are parsed from the service's notes field.

---

## User Stories

- **As a** DevOps engineer, **I want to** see all CronJobs with their schedule and suspension status, **so that** I can verify job configurations.
- **As a** developer, **I want to** view the last run logs of a CronJob, **so that** I can debug job failures.
- **As a** platform engineer, **I want to** filter CronJobs by cluster and namespace, **so that** I can audit scheduled jobs across environments.

---

## Acceptance Criteria

- [x] AC-1: Table displays CronJobs with: Status dot, Name, Namespace (badge), Cluster, Environment (badge), Schedule (CRON expression), and Actions.
- [x] AC-2: Schedule is parsed from the `notes` field via regex pattern.
- [x] AC-3: Container image is parsed from the `notes` field and displayed as truncated text.
- [x] AC-4: Suspended status shown instead of Active/Inactive for CronJobs.
- [x] AC-5: Expandable inline log rows with horizontal scroll and color-coded log levels (INFO=blue, ERROR=red, WARN=yellow, DEBUG=purple).
- [x] AC-6: CronJob "Last Run Logs" button expands inline (same as APIs/WebApps) instead of a separate modal.
- [x] AC-7: Sortable columns, filter bar (search, cluster, namespace, environment, status dropdowns), and pagination.
- [x] AC-8: Handles case where CronJob pod logs are cleaned up — shows job status instead.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/services/cronjobs` | `?environment` | `ServiceInfoDto[]` | CronJobs only |
| GET | `/api/kubernetes/logs` | `name, ns, context, type=CronJob, tailLines?` | `PodLogsResult` | Last run logs |

### Notes Field Parsing

The `notes` field of CronJob ServiceInfo entries contains embedded metadata:

```
Schedule: */5 * * * *
Image: myregistry.azurecr.io/my-service:latest
```

- `parseSchedule(notes)`: Extracts CRON expression via regex.
- `parseImage(notes)`: Extracts container image via regex.

---

## UI Behavior

- **Schedule Column:** Displays extracted CRON expression in code-style font.
- **Image Column:** Displays last segment of container image path, truncated.
- **Inline Logs:** Expandable row below the table row (same as APIs/WebApps). Shows:
  - Pod name, Container name, Status, Restart count in header bar.
  - Color-coded log lines with horizontal scroll: INFO (blue), ERROR (red), WARN (yellow), DEBUG (purple).
  - Refresh button to reload logs.
  - Left border indicator per log level for quick visual scanning.

---

## Edge Cases

- **Schedule missing from notes:** Display "-" or empty.
- **Image missing from notes:** Display "-" or empty.
- **CronJob pod cleaned up:** API returns job status info; display "Pod logs have been cleaned up. Job status: [status]".
- **CronJob suspended:** Status badge shows "Suspended" instead of active/inactive.

---

## Dependencies

- Backend: `IServiceInfoRepository.GetServicesByTypeAsync("CronJob")`.
- Backend: `IKubernetesLiveService.GetPodLogsAsync(name, ns, context, type: "CronJob")`.
- Frontend: `DashboardService.getCronJobs()`, `getPodLogs()`.
- Pod log retrieval requires: CronJob name → find owned Job → find owned Pod → read logs.

---

## Out of Scope

- CronJob creation, suspension, or schedule modification from the UI.
- Job execution triggering.
- Historical job run tracking.
