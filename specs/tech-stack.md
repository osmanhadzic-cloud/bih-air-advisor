# Tech stack

| Part | Choice |
|---|---|
| Backend | .NET 10, C#, ASP.NET Core Web API, Entity Framework Core 10 (Npgsql) |
| Frontend | Angular, TypeScript, Angular CLI |
| Database | PostgreSQL 16, EF Core migrations (from phase 2) |
| Tests | xUnit against real PostgreSQL; Vitest |
| Automation | n8n |
| Agent access | MCP server in C# |
| Ask feature (RAG) | PostgreSQL search finds the sources; an AI model writes the answer |
| Hosting | One DigitalOcean server running Docker Compose, created by Terraform |
| CI/CD | GitHub Actions |
| Data | Open-Meteo Air Quality and Forecast APIs |

## Rules
- Schema changes go only through EF Core migrations.
- Backend tests run on a temporary PostgreSQL database, never SQLite or development data.
- Input is validated at the API boundary, and the database enforces its own limits.
- Users can read and change only their own wardrobe and alert rules.
- Advice rules are plain C# methods with tests.
- The AI model receives only the question and the sources found. If it is unavailable, the app still shows the sources.
- Tests never call Open-Meteo or the AI model.
- Secrets come from the environment and are never in git. Terraform state is never in git.
- A new dependency needs a reason in the phase plan.

## Data flow
Open-Meteo -> n8n (hourly) -> ASP.NET Core -> PostgreSQL -> Angular

Angular never calls Open-Meteo directly. The app therefore keeps its own history and still works when the source is down.

## Planned tables
`users`, `cities`, `measurements`, `clothing_items`, `conditions`, `item_conditions`, `alert_rules`

- One-to-many: city to measurements, user to clothing items, user to alert rules.
- Many-to-many: clothing items to conditions, through `item_conditions`.

## Draft advice rules
| Condition | Advice |
|---|---|
| Feels below 5 C | Winter jacket, layers |
| Feels 5 to 15 C | Light jacket or hoodie |
| Feels above 15 C | Light clothing |
| Rain probability 50 % or more | Umbrella |
| European AQI above 60 | Warning and FFP2 mask |
| European AQI above 80 | Also limit time outdoors |
