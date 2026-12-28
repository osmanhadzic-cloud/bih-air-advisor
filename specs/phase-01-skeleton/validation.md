# Phase 1: Skeleton - Validation

Tick an item only after actually checking it.

## Automated checks
- [ ] In `backend/`: `dotnet format --verify-no-changes && dotnet build && dotnet test` passes.
- [ ] In `frontend/`: `npm run build && npm test -- --watch=false` passes.
- [ ] Both CI jobs pass on the pull request.
- [ ] CI fails when a test fails. Check this with a temporary commit on a separate test branch.

## Manual checks
- [ ] `docker compose up -d` starts PostgreSQL and it becomes healthy.
- [ ] Data in PostgreSQL is kept after `docker compose down` and `docker compose up -d`.
- [ ] `GET /health` returns 200 and the expected body.
- [ ] With PostgreSQL stopped, `GET /health` returns 503 within 5 seconds and shows no error details.
- [ ] The page shows "healthy" when everything runs.
- [ ] The page shows "database unavailable" when PostgreSQL is stopped.
- [ ] The page shows "API unavailable" when the backend is stopped.

## Repository
- [ ] `.env` is ignored by git, and no commit contains a secret.
- [ ] The project runs from a fresh clone using only the README.

## Finish
- [ ] The phase 1 status in `specs/roadmap.md` is updated.
- [ ] The pull request is merged with green CI.
