# Task Manager — Full Stack Assessment

A full-stack task management application built with **.NET 10 Web API** (Clean Architecture) and **React + TypeScript** (Vite).

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | React 19, TypeScript, Vite, Axios, React Router v7, React Hot Toast |
| API | ASP.NET Core 10 Web API, JWT Bearer Auth, Swagger/OpenAPI |
| Application | C# services, custom validators, exception types |
| Infrastructure | Raw ADO.NET (Microsoft.Data.Sqlite), BCrypt password hashing |
| Database | SQLite (file-based, zero-config) |
| Tests | xUnit, Moq, FluentAssertions — 40 unit tests |

> **No Entity Framework, Dapper, or MediatR used** — all data access is raw SQL via `Microsoft.Data.Sqlite`.

---

## Architecture

```
TaskManager.sln
├── TaskManager.Domain          # Entities, repository interfaces, enums (no dependencies)
├── TaskManager.Application     # Services, DTOs, validators, custom exceptions (→ Domain)
├── TaskManager.Infrastructure  # ADO.NET repositories, JWT generator, BCrypt hasher (→ Application)
├── TaskManager.API             # ASP.NET controllers, middleware, DI wiring (→ Application, Infrastructure)
├── TaskManager.Tests           # xUnit tests for services, validators, controllers
└── frontend/                   # React + TypeScript SPA (Vite)
```

**Dependency direction:** API → Application → Domain ← Infrastructure

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

---

## Quick Start

### 1. Run the API

```bash
cd TaskManager.API
dotnet run
```

The API starts at **http://localhost:5000**.  
Swagger UI: **http://localhost:5000/swagger**

The SQLite database (`taskmanager.db`) is created automatically and seeded with demo data on first run.

### 2. Run the Frontend

```bash
cd frontend
npm install
npm run dev
```

The app opens at **http://localhost:5173**.

---

## Demo Credentials

| Field | Value |
|---|---|
| Email | `demo@taskmanager.com` |
| Password | `Demo@1234` |

Pre-seeded tasks: Set up CI/CD, Write unit tests, Deploy to production, Code review.

---

## API Endpoints

### Auth — `/api/auth`

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/register` | No | Create a new account |
| POST | `/login` | No | Login and get JWT token |
| GET | `/me` | Yes | Get current user profile |
| GET | `/public` | No | Public demo endpoint |

### Tasks — `/api/tasks`

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| GET | `/` | Yes | Get all tasks for current user |
| GET | `/{id}` | Yes | Get task by ID |
| POST | `/` | Yes | Create a task |
| PUT | `/{id}` | Yes | Update a task |
| DELETE | `/{id}` | Yes | Delete a task |

All task endpoints are scoped to the authenticated user — users cannot access each other's tasks.

---

## Running Tests

```bash
dotnet test
```

**40 tests** across three suites:
- `TaskServiceTests` — 9 tests
- `UserServiceTests` — 8 tests
- `TaskValidatorTests` — 6 tests
- `UserValidatorTests` — 8 tests
- `TasksControllerTests` — 7 tests
- Additional controller auth tests — 2 tests

---

## Task Fields

```json
{
  "title": "string (required, max 200)",
  "description": "string (required)",
  "status": 0,
  "dueDate": "2026-06-01T00:00:00Z"
}
```

Status values: `0 = Todo`, `1 = InProgress`, `2 = Done`

---

## GenAI Tool Usage (Assessment Section)

**Tool used:** Claude Code (Anthropic)

**Prompt used to scaffold the API:**
> "Generate a RESTful ASP.NET Core 10 Web API for a task management system using Clean Architecture. No Entity Framework, Dapper, or MediatR. Use raw ADO.NET with Microsoft.Data.Sqlite. Tasks have title, description, status (Todo/InProgress/Done), due_date, and belong to a user. Include JWT authentication, a separate auth controller with register/login/me endpoints, custom validators, custom exception types, and an xUnit test suite with Moq and FluentAssertions. Structure: Domain (entities, interfaces), Application (services, DTOs, validators), Infrastructure (repositories, JwtTokenGenerator, BCrypt hasher), API (controllers, middleware, DI registration)."

**How I validated and improved the output:**
1. **Build errors caught immediately** — Swashbuckle 10.x uses `Microsoft.OpenApi` v2 with breaking API changes; pinned to v6.9.0 which uses the classic `OpenApiSecurityScheme` pattern.
2. **TypeScript `enum` incompatibility** — Vite 8 enables `erasableSyntaxOnly` by default; replaced with a `const` object pattern that emits no runtime overhead.
3. **Unused imports** — removed `useEffect`/`useAuth` imports flagged by `tsc -b`.
4. **Security review** — confirmed JWT `NameClaimType` maps to `ClaimTypes.NameIdentifier` so `User.FindFirstValue` works correctly in controllers.
5. **Ownership enforcement** — verified that every task query and mutation checks `UserId == currentUserId` before acting, preventing IDOR.

---

## Project Structure (Frontend)

```
frontend/src/
├── api/          # Axios client, auth.ts, tasks.ts
├── components/   # Navbar, TaskCard, TaskForm, Modal
├── hooks/        # useAuth (localStorage token management)
├── pages/        # LoginPage, RegisterPage, TasksPage (Kanban board)
└── types/        # Shared TypeScript types
```
