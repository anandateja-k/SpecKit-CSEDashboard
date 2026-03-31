# Tasks — Service Registry

> Ordered task breakdown for the unified Services listing feature.

---

## Feature Name

`service-registry`

## Status Legend

- `[ ]` Not started
- `[~]` In progress
- `[x]` Completed
- `[-]` Skipped / Not applicable

---

## Tasks

### Phase 1: Domain & Data Layer
- [x] Task 1.1: Define `ServiceInfo` entity with type, environment, category, URL fields, team info, timestamps, and IsActive flag.
- [x] Task 1.2: Define `IServiceInfoRepository` with GetAll, GetByType, GetByEnvironment, GetByCategory, CRUD methods.

### Phase 2: Application Layer
- [x] Task 2.1: Create `ServiceInfoDto` with 1:1 mapping from ServiceInfo.
- [x] Task 2.2: Create `GetAllServicesQuery(Type?, Environment?, Category?)` and handler.
- [x] Task 2.3: Create `CreateServiceCommand` with all service fields.
- [x] Task 2.4: Implement `CreateServiceCommandHandler` — creates entity, saves, returns DTO.
- [x] Task 2.5: Implement `CreateServiceCommandValidator` — validate Name (required, max 200), Type (required, enum), Environment (required), Category (required).

### Phase 3: Infrastructure Layer
- [x] Task 3.1: Implement `ServiceInfoRepository` with all query methods.
- [x] Task 3.2: Configure DbContext for ServiceInfo entity.

### Phase 4: API Layer
- [x] Task 4.1: Create `ServicesController` with route prefix `/api/services`.
- [x] Task 4.2: Implement GET `/api/services` with query param filters.
- [x] Task 4.3: Implement GET `/api/services/apis` for APIs filter.
- [x] Task 4.4: Implement GET `/api/services/cronjobs` for CronJobs filter.
- [x] Task 4.5: Implement GET `/api/services/webapps` for WebApps filter.
- [x] Task 4.6: Implement POST `/api/services` for service creation.

### Phase 5: Frontend
- [x] Task 5.1: Add `getServices()`, `getApis()`, `getCronJobs()`, `createService()` to DashboardService.
- [x] Task 5.2: Create `ServicesComponent` with tabbed layout.
- [x] Task 5.3: Implement tab navigation (All / APIs / CronJobs / WebApps / Functions) with counts.
- [x] Task 5.4: Implement search box with real-time filtering.
- [x] Task 5.5: Implement environment and category dropdown filters.
- [x] Task 5.6: Implement service card grid with icon, name, description, badges, status dot.
- [x] Task 5.7: Add action links (App URL, Swagger, Health, Repository, Azure DevOps).
- [x] Task 5.8: Add card footer with team, contact, and notes.
- [x] Task 5.9: Add empty state display.
- [x] Task 5.10: Configure lazy-loaded route `/services`.

### Phase 6: Data Seeding
- [x] Task 6.1: Auto-create ServiceInfo entries from K8s Services during data seeding.
- [x] Task 6.2: Auto-detect service type from name patterns.
- [x] Task 6.3: Auto-detect environment from namespace prefix.
- [x] Task 6.4: Map known Finance services to wiki URLs for Swagger/Health endpoints.

---

## Notes

- Service types are string-based: "API", "CronJob", "WebApp", "Function".
- Environment detection: dev-* → Development, qa-* → QA, uat-* → UAT, staging-* → Staging, else Production.
- Known services have hardcoded wiki URLs for Swagger and Health check endpoints.
