# Spec Template

> Feature specification defining WHAT the feature does.

---

## Feature Name

`<feature-name>`

## Summary

_One-paragraph description of the feature and its value to the user._

---

## User Stories

- **As a** [role], **I want to** [action], **so that** [benefit].

---

## Acceptance Criteria

- [ ] AC-1: _Description_
- [ ] AC-2: _Description_
- [ ] AC-3: _Description_

---

## Data Contract

### API Endpoints

| Method | Route | Request | Response | Description |
|--------|-------|---------|----------|-------------|
| GET | `/api/...` | — | `TypeDto[]` | _Description_ |

### Models / DTOs

```typescript
interface ExampleDto {
  id: string;
  name: string;
}
```

---

## UI Behavior

- _Describe key UI interactions._
- _Loading states, error states, empty states._
- _Filtering, sorting, pagination behavior._

---

## Edge Cases

- _What happens when data is empty?_
- _What happens on API failure?_
- _What happens with large datasets?_

---

## Dependencies

- _Other features this depends on._
- _External services required._

---

## Out of Scope

- _What this feature explicitly does NOT do._
