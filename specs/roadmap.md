# Roadmap

Deadline: 10 January 2027. There are 10 phases with one spec each. Large phases are split into small steps.
Each step has its own branch and pull request, and leaves the app working.

| Step | Work | Done when | Target | Status |
|---|---|---|---|---|
| **1** | Constitution and skeleton | Backend, Angular and PostgreSQL run locally; health answers | 27 Dec | In progress |
| **2** | Database schema | Migrations create all tables; seed data; tests | 28 Dec | Planned |
| **3a** | Authentication API | Register, log in, log out; hashed passwords; protected endpoint | 29 Dec | Planned |
| **3b** | Authentication pages | Register and login pages; protected pages redirect to login | 29 Dec | Planned |
| **4a** | Cities and measurements API | List cities; read latest and past measurements | 30 Dec | Planned |
| **4b** | Wardrobe API | Create, read, update and delete own clothing with conditions | 30 Dec | Planned |
| **4c** | Alert rules API | Create, read, update and delete own rules | 30 Dec | Planned |
| **4d** | Advice API | Clothing, umbrella and mask advice from tested rules | 31 Dec | Planned |
| **5a** | Today page | Shows city, air, weather and advice | 1 Jan | Planned |
| **5b** | Wardrobe page | Full create, read, update and delete in Angular | 1 Jan | Planned |
| **5c** | Alert rules page | Full create, read, update and delete in Angular | 2 Jan | Planned |
| **6a** | Hourly import | n8n imports Open-Meteo data; export committed | 3 Jan | Planned |
| **6b** | Morning message | n8n sends advice and alerts; export committed | 3 Jan | Planned |
| **7** | MCP server | `get_air_quality`, `what_to_wear`, `add_clothing_item` work from an agent | 4 Jan | Planned |
| **8a** | Search | Finds relevant app data and health guidance | 5 Jan | Planned |
| **8b** | Ask feature | AI answers from the search results and shows sources | 5 Jan | Planned |
| **9a** | Hosting | Terraform creates the DigitalOcean server; app and n8n are live | 6 Jan | Planned |
| **9b** | Continuous deployment | Every merge to main deploys and checks health | 7 Jan | Planned |
| **10** | Final polish | README complete, checks green, no known bugs | 8 Jan | Planned |

9 and 10 January are kept free for problems.

To change direction, update this file and the phase spec first, then the code.
