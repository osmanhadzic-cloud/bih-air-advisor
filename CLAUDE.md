# Agent rules

Read `specs/mission.md`, `specs/tech-stack.md` and `specs/roadmap.md` before working.

## Process
- Work on one roadmap step at a time, on its own branch: `phase-N-short-name` or `phase-Na-short-name`.
- Never put work from two phases in one pull request.
- Each phase has one spec, shared by its steps. Write `requirements.md`, `plan.md` and `validation.md` in `specs/phase-NN-name/` before code.
- To change direction, update the roadmap and spec first.
- Make small commits. Merge only through a pull request with green CI.
- Tick a validation item only after actually checking it.

## Code
- Backend logic needs tests. Tests use real PostgreSQL, not SQLite.
- Schema changes go through EF Core migrations.
- Validate input at the API boundary.
- Keep advice rules in plain, tested C# methods.
- Prefer the simplest solution; do not add features outside the spec.

## Secrets
- Never commit or print keys, passwords or connection strings. Use `.env`, which is ignored by git.
- Never ask the user to paste a secret into chat.

## Checks
- Backend, in `backend/`: `dotnet format --verify-no-changes && dotnet build && dotnet test`
- Frontend, in `frontend/`: `npm run build && npm test -- --watch=false`
