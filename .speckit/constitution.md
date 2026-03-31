# Constitution — InmarCSE-Dashboard

> Engineering rules, standards, and conventions governing the InmarCSE-Dashboard project.

---

## 1. Project Identity

- **Name:** InmarCSE-Dashboard
- **Purpose:** A real-time Kubernetes dashboard for monitoring Azure Kubernetes Service clusters, deployments, pods, APIs, CronJobs, and web applications across Inmar Intelligence environments.
- **Owner:** Inmar Intelligence
- **Version:** 1.0

---

## 2. Architecture

### 2.1 Backend — Clean Architecture + CQRS

| Layer | Project | Responsibility |
|-------|---------|----------------|
| **Domain** | `InmarCSE-Dashboard.Domain` | Entities, repository interfaces. Zero external dependencies. |
| **Application** | `InmarCSE-Dashboard.Application` | CQRS queries/commands via MediatR, DTOs, AutoMapper profiles, FluentValidation. |
| **Infrastructure** | `InmarCSE-Dashboard.Infrastructure` | EF Core DbContext, repository implementations, Kubernetes live service, data seeding. |
| **API** | `InmarCSE-Dashboard.Api` | ASP.NET Core 8 controllers, DI composition root, CORS, Swagger, health checks. |

**Rules:**
- Domain layer MUST NOT reference any other project.
- Application layer references Domain only.
- Infrastructure layer references Domain and Application.
- API layer references all layers and serves as the composition root.
- All data access MUST go through repository interfaces defined in Domain.
- All business logic MUST be in Application layer handlers, never in controllers.

### 2.2 Frontend — Angular 17 Standalone

| Concern | Location | Convention |
|---------|----------|------------|
| **Features** | `src/app/features/<feature>/` | One folder per feature. Standalone components with lazy loading. |
| **Core Services** | `src/app/core/services/` | Singleton services (DashboardService, AuthService). |
| **Core Models** | `src/app/core/models/` | TypeScript interfaces matching backend DTOs. |
| **Shared Components** | `src/app/shared/components/` | Reusable UI components (sidebar, header, stat-card). |
| **Styles** | `src/styles/` | SCSS variables, mixins, shared list-page styles. |
| **Environments** | `src/environments/` | Environment-specific config (API URL, auth settings). |

**Rules:**
- All feature components MUST be standalone and lazy-loaded.
- All HTTP calls MUST go through `DashboardService`; components never call `HttpClient` directly.
- Models MUST mirror backend DTOs. Changes to DTOs require matching frontend model updates.
- No centralized state store; use RxJS Observables and component-level state.
- Sidebar navigation items MUST have `title` attributes for tooltip display on icon hover.

---

## 3. Technology Stack

### 3.1 Backend
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Runtime |
| ASP.NET Core | 8.0 | Web API framework |
| Entity Framework Core | 8.x | ORM / data access |
| MediatR | Latest | CQRS mediator |
| FluentValidation | Latest | Command/query validation |
| AutoMapper | 13.x | Entity-to-DTO mapping |
| Serilog | Latest | Structured logging |
| KubernetesClient | 14.x | Live K8s cluster queries |
| SQL Server | — | Production database |
| In-Memory DB | — | Local development fallback |

### 3.2 Frontend
| Technology | Version | Purpose |
|------------|---------|---------|
| Angular | 17.3 | SPA framework |
| Angular Material | 17.3 | UI component library |
| Azure MSAL | 3.0 | Azure AD authentication |
| RxJS | 7.8 | Reactive async operations |
| TypeScript | 5.4 | Type-safe JavaScript |
| SCSS | — | Styling preprocessor |

---

## 4. Coding Standards

### 4.1 C# / .NET
- Use `record` types for MediatR queries and commands.
- All repository read methods MUST use `AsNoTracking()`.
- Queries MUST NOT modify state. Commands MUST NOT return collections.
- Use `IRequest<T>` for all MediatR handlers.
- Validation rules go in dedicated `AbstractValidator<T>` classes.
- Controllers MUST be thin: send MediatR request, return result.
- Use structured logging via Serilog with context enrichment.
- Follow C# naming conventions: PascalCase for public members, camelCase for private fields prefixed with `_`.

### 4.2 TypeScript / Angular
- Use standalone components (no NgModules for features).
- Use `OnInit` / `OnDestroy` lifecycle hooks; clean up subscriptions in `OnDestroy`.
- Use `trackBy` functions in all `*ngFor` directives.
- Services use `inject()` function or constructor injection.
- Component styles scoped via Angular encapsulation (component SCSS files).
- Follow Angular style guide: kebab-case filenames, PascalCase class names.

### 4.3 SCSS / Styling
- Use Inmar brand color palette defined in `_variables.scss`.
- Primary: `$deep-plum (#303584)`, Accent: `$timeless-teal (#03878C)`, Alert: `$firey-sunset (#F15A22)`.
- Font: Montserrat (primary), Arial (fallback).
- Use spacing scale variables (`$spacing-xs` through `$spacing-xxl`).
- Use shadow variables (`$shadow-sm` through `$shadow-xl`).

---

## 5. API Design

- Base path: `/api/`
- RESTful resource naming: plural nouns (`/clusters`, `/deployments`, `/services`).
- Filter parameters via query strings (`?type=API&environment=Production`).
- Live Kubernetes data under `/api/kubernetes/` namespace.
- Return `200 OK` for successful GETs, `201 Created` for POSTs, `404 Not Found` when resource missing.
- All endpoints return JSON.
- CORS: Allowed origins configured in `appsettings.json` under `CorsOrigins`.
- Health check at `/health`.
- Swagger documentation at `/swagger`.

---

## 6. Data Model Conventions

- All entities have a `Guid Id` primary key.
- Timestamp fields: `CreatedAt`, `LastUpdatedAt` (UTC).
- Soft naming: `IsActive` for soft-delete flag, `Status` for runtime state.
- Navigation properties: parent references and child collections.
- Cascade delete enabled for parent-child relationships.

---

## 7. Environment Strategy

| Environment | API URL | Angular URL | Auth |
|-------------|---------|-------------|------|
| Development | `http://localhost:5000/api` | `http://localhost:4200` | Disabled (mock user) |
| Production | `https://prod-inm-dashboard-api.azurewebsites.net/api` | `https://prod-inm-dashboard-spa.azurewebsites.net` | Azure AD SSO |

- Namespace-to-environment mapping: `dev-*` → Development, `qa-*` → QA, `uat-*` → UAT, `staging-*` → Staging, else → Production.
- Service type detection: name contains "api" → API type.

---

## 8. Security Rules

- Production auth via Azure AD (MSAL) with scopes: `User.Read`, `openid`, `profile`.
- HTTP interceptor attaches bearer tokens to API requests in production.
- MSAL guard protects routes in production.
- CORS restricted to configured origins only.
- No secrets in source code; use `appsettings.{Environment}.json` and environment variables.

---

## 9. Testing Standards

- Unit tests for Application layer handlers and validators.
- Integration tests for repository implementations.
- Frontend component tests for critical UI flows.
- Use In-Memory database for test isolation.

---

## 10. Branching & Deployment

- Feature branches off `main`.
- PRs require review before merge.
- CI/CD via Azure DevOps pipelines.
- Deployment targets: Azure App Service (API + SPA).

---

## 11. SpecKit Conventions

- Every feature MUST have a `spec.md`, `plan.md`, and `tasks.md` in `.speckit/features/<feature-name>/`.
- Specs define WHAT the feature does (acceptance criteria, data contracts).
- Plans define HOW the feature is implemented (architecture decisions, component breakdown).
- Tasks define the ordered work breakdown (actionable steps with status tracking).
- Templates in `.speckit/templates/` define the standard format for each document.
- Update spec documents when feature behavior changes.
