# Spec — Service Registry

> Feature specification for the unified Services listing page (APIs, CronJobs, WebApps, Functions).

---

## Feature Name

`service-registry`

## Summary

The Service Registry is a unified discovery page for all registered services across the infrastructure. It aggregates APIs, CronJobs, WebApps, and Functions into a single tabbed interface with filtering by type, environment, and category. Each service card provides quick access to the app URL, Swagger documentation, health checks, repository, and Azure DevOps pipeline. Services are auto-discovered from Kubernetes during data seeding.

---

## User Stories

- **As a** developer, **I want to** search for a service by name, **so that** I can quickly find its URL and documentation.
- **As a** team lead, **I want to** filter services by environment (Production, QA, Dev), **so that** I can audit what's deployed where.
- **As a** DevOps engineer, **I want to** see the health status and pipeline status of each service, **so that** I can identify services needing attention.
- **As a** new team member, **I want to** browse all available APIs with their Swagger URLs, **so that** I can learn the service landscape.

---

## Acceptance Criteria

- [x] AC-1: Tab navigation for All Services / APIs / CronJobs / WebApps / Functions, each showing the count.
- [x] AC-2: Text search filters services by name, description, or team.
- [x] AC-3: Environment dropdown filters by Production, QA, Staging, Development.
- [x] AC-4: Category dropdown filters by service category (Finance, Healthcare, etc.).
- [x] AC-5: Each service is displayed as a card with: icon (by type), name, description, type/environment/category badges, active status indicator.
- [x] AC-6: Action links on each card: Open App URL, Swagger Documentation, Health Check, Source Repository, Azure DevOps Pipeline.
- [x] AC-7: Card footer shows team name, contact email, and notes.
- [x] AC-8: Empty state displayed when no services match filters.
- [x] AC-9: Services can be created via POST `/api/services` with validation.

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/services` | `?type&environment&category` | `ServiceInfoDto[]` | All services, filterable |
| GET | `/api/services/apis` | `?environment` | `ServiceInfoDto[]` | APIs only |
| GET | `/api/services/cronjobs` | `?environment` | `ServiceInfoDto[]` | CronJobs only |
| GET | `/api/services/webapps` | `?environment` | `ServiceInfoDto[]` | WebApps only |
| POST | `/api/services` | `CreateServiceCommand` | `ServiceInfoDto` | Create new service |

### Models

```typescript
interface ServiceInfo {
  id: string;
  name: string;
  type: string;           // "API" | "CronJob" | "WebApp" | "Function"
  description: string;
  environment: string;     // "Production" | "QA" | "Staging" | "Development"
  category: string;        // "Finance" | "Healthcare" | etc.
  url: string;
  swaggerUrl: string;
  healthCheckUrl: string;
  repository: string;
  azureDevOpsLink: string;
  pipelineStatus: string;
  team: string;
  contactEmail: string;
  clusterName: string;
  namespace: string;
  isActive: boolean;
  createdAt: string;
  lastUpdatedAt: string;
  notes: string;
}
```

### Create Service Validation Rules
- `Name`: Required, max 200 characters.
- `Type`: Required, must be "API", "CronJob", "WebApp", or "Function".
- `Environment`: Required.
- `Category`: Required.

---

## UI Behavior

- **Tabs:** Clicking a tab sets the type filter. Tab labels show count of matching services.
- **Search:** Real-time text filtering across name, description, and team fields.
- **Dropdowns:** Environment and Category dropdowns apply server-side filters via query parameters.
- **Service Cards:** Grid layout (responsive). Each card has:
  - Icon: `api` for API, `schedule` for CronJob, `web` for WebApp, `bolt` for Function.
  - Colored dot for active/inactive status.
  - Action links are conditionally shown (only if URL is present).
- **Empty State:** Centered icon with "No services found" message.

---

## Edge Cases

- **No services registered:** Show empty state on all tabs.
- **Service with no URL/Swagger/Health:** Corresponding action link hidden.
- **Very long description/notes:** Truncated with ellipsis.
- **API failure:** Error message displayed.

---

## Dependencies

- Backend: `IServiceInfoRepository` for data access.
- Backend: `GetAllServicesQuery`, `CreateServiceCommand` + handlers.
- Frontend: `DashboardService` methods for fetching and filtering.
- Data: `DataSeederHostedService` auto-creates ServiceInfo entries from K8s resources.

---

## Out of Scope

- Service editing or deletion from the UI.
- Automated health check execution (URLs are links only).
- Service dependency mapping.
