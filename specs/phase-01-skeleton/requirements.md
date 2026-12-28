# Phase 1: Skeleton - Requirements

## Goal
The backend, the Angular app and PostgreSQL run locally and are connected. CI checks every pull request.

## In scope
1. **Database:** PostgreSQL 16 runs in Docker Compose and keeps its data after a restart.
2. **Backend:** a .NET 10 API with one endpoint, `GET /health`.
3. **Frontend:** an Angular app with one page that shows the app name and the health status.
4. **Tests:** at least one backend test against real PostgreSQL and one frontend test.
5. **CI:** GitHub Actions runs the backend and frontend checks on every pull request and on `main`.
6. **Setup guide:** the README explains how to run and check the project.

## Health endpoint
| Situation | Status | Body |
|---|---|---|
| API and database work | 200 | `{"status":"healthy","database":"up"}` |
| Database cannot be reached | 503 | `{"status":"unhealthy","database":"down"}` |

- It answers within 5 seconds, even when the database is down.
- It never returns error details or connection strings.

## Health page
The page shows one of four states: checking, healthy, database unavailable, or API unavailable.

## Configuration
- Local settings come from `.env`, which is ignored by git.
- `.env.example` lists every setting with placeholder values and is committed.

## Out of scope
Application tables and migrations (phase 2), authentication (phase 3), page design (phase 5), n8n (phase 6) and deployment (phase 9).
