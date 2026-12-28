# Phase 1: Skeleton - Plan

Branch: `phase-1-skeleton`. One pull request, with small commits in the order below.

## Prerequisites
.NET 10 SDK, Node.js LTS and Docker Desktop.

## Steps
1. **Repository files:** add `.gitignore`, `.gitattributes` and `.env.example`.
2. **Database:** add `docker-compose.yml` with PostgreSQL 16, a named volume and a health check. The port is open only to the local computer.
3. **Backend:** create the solution, API project and test project. Add the EF Core context, without tables, and `GET /health`.
4. **Backend tests:** test the healthy response against a temporary PostgreSQL container, and the 503 response with an unreachable database.
5. **Frontend:** create the Angular app and the health page. The development server forwards `/api` to the backend, so CORS is not needed.
6. **Frontend tests:** test the four page states with a fake HTTP backend.
7. **CI:** add one workflow with separate backend and frontend jobs that run the checks in `CLAUDE.md`.
8. **README:** add the prerequisites, setup, run and check commands.

## Structure
```text
backend/
  ZrakBiH.slnx
  src/ZrakBiH.Api/
  tests/ZrakBiH.Api.Tests/
frontend/
.github/workflows/ci.yml
docker-compose.yml
.env.example
```

## Dependencies
| Package | Reason |
|---|---|
| Npgsql.EntityFrameworkCore.PostgreSQL | Connects EF Core to PostgreSQL |
| DotNetEnv | Loads `.env` in development, because .NET does not read it by default |
| xUnit, Microsoft.AspNetCore.Mvc.Testing | Run tests against the API in memory |
| Testcontainers.PostgreSql | Starts a temporary PostgreSQL, the same way locally and in CI |

Angular and Vitest come with the Angular CLI project.

## Decisions
- The backend serves `/health`. The development server removes the `/api` prefix, so the page calls `/api/health`.
- Only PostgreSQL runs in Docker in this phase. The API and Angular app run directly, which makes development faster.
- Backend tests need Docker to be running.
