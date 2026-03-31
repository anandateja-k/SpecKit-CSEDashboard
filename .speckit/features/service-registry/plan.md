# Plan — Service Registry

> Implementation strategy for the unified Services listing feature.

---

## Feature Name

`service-registry`

## Architecture Decisions

- **Unified query with type filter:** `GetAllServicesQuery` accepts optional Type, Environment, and Category filters. The handler applies mutual exclusive filtering in priority order.
- **Service type as string enum:** Type field is a string ("API", "CronJob", "WebApp", "Function") rather than a numeric enum, for flexibility and readability.
- **Auto-discovery:** Services are auto-populated by the data seeder from K8s Service and CronJob resources. Manual registration via POST is also supported.
- **Client-side tabs + server-side filters:** Tab selection changes the type parameter sent to the API; search is client-side on the returned set.

---

## Backend Implementation

### Domain Layer
- **Entity:** `ServiceInfo` — comprehensive entity with type, environment, metadata, links, team info.
- **Interface:** `IServiceInfoRepository` with GetAll, GetByType, GetByEnvironment, GetByCategory, CRUD operations.

### Application Layer
- **Query:** `GetAllServicesQuery(string? Type, string? Environment, string? Category)`.
- **Handler:** Applies first non-null filter: Type → Environment → Category → GetAll.
- **Command:** `CreateServiceCommand` with all service fields.
- **Validator:** `CreateServiceCommandValidator` enforces required Name, valid Type, required Environment, required Category.
- **DTO:** `ServiceInfoDto` — 1:1 mapping from `ServiceInfo`.

### Infrastructure Layer
- `ServiceInfoRepository` implements all filter methods with `AsNoTracking()`.
- Ordered by Category, then Name.

### API Layer
- **Controller:** `ServicesController` at `/api/services`.
- Multiple GET endpoints for typed access (apis, cronjobs, webapps).
- POST endpoint for service creation.

---

## Frontend Implementation

### Components
- **`ServicesComponent`** (`/services`) — unified tabbed view.
  - State: `services[]`, `filtered[]`, `activeTab`, `searchTerm`, `environmentFilter`, `categoryFilter`.
  - `setTab(type)`: Switches tab, calls `applyFilters()`.
  - `applyFilters()`: Combines tab type filter + search + environment + category.
  - `getServiceIcon(type)`: Returns Material icon name per service type.

### Services
- `DashboardService.getServices(type?, env?, category?): Observable<ServiceInfo[]>`
- `DashboardService.createService(service): Observable<ServiceInfo>`

### Routing
- `/services` → lazy-loaded `ServicesComponent`.

---

## Data Flow

```
User navigates to /services
  → ServicesComponent.ngOnInit()
  → DashboardService.getServices()
  → GET /api/services
  → GetAllServicesQueryHandler → ServiceInfoRepository
  → Returns ServiceInfoDto[]
  → User clicks "APIs" tab → applyFilters(type="API")
  → User types search → applyFilters() filters locally
  → User selects environment dropdown → re-fetches from API with ?environment=Production
```

---

## Risks & Mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Duplicate services from multiple seeder runs | Medium | Seeder should check existence before creating |
| Service type validation bypassed | Low | FluentValidation enforces valid types on create |
| Large number of services | Low | Pagination can be added; current scale is manageable |
