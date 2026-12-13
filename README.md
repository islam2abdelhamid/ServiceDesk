# ServiceDesk

A service desk / help desk app for handling employee requests (HR, IT, etc.).

The main screen is **My Work**: an agent's personal dashboard of requests, approvals, tasks and reminders, each tracked against SLA timers.

## Features (planned)

- **Queues with counts:** Waiting for me, Assigned to me, Approvals, Tasks, Unassigned, Collaborations
- **Request cards:** owner/status tag, priority (Critical → Low), title, category breadcrumb, first-response and resolution SLA bars, last update, requester and department, ticket ID (`SUP-…`)
- **Toolbar:** search, sort (e.g. last update), fullscreen, layout toggle
- **Pending actions panel:** approve or reject approvals, complete tasks, postpone or mute reminders
- **Participations:** other requests I take part in
- **Due soon:** upcoming dated events
- **Global search:** users, groups, companies, articles, requests and admin options
- **Notifications** and a **New Request** button

## Tech stack

| Part | Stack |
| --- | --- |
| Backend | ASP.NET Core 8 Web API, Swagger (Swashbuckle) |
| Database | SQL Server 2022 (Docker) |
| Frontend | TanStack Start (React 19, TanStack Router and Form), Vite 8, Tailwind CSS v4, shadcn/ui (Radix), lucide-react, Zod, Biome |

## Repository layout

```
ServiceDesk/
├── docker-compose.yml        # sqlserver + api + web
├── .env.example              # copy to .env
├── backend/
│   ├── Dockerfile
│   ├── ServiceDesk.sln
│   └── ServiceDesk.Api/      # ASP.NET Core Web API
└── frontend/                 # TanStack Start app
    ├── Dockerfile
    └── src/
        ├── routes/           # file-based routes
        ├── components/       # app components (+ ui/ for shadcn)
        ├── hooks/
        └── lib/
```

## Run everything with Docker

```bash
cp .env.example .env       # then set a strong MSSQL_SA_PASSWORD
docker compose up -d --build
```

| Service | URL |
| --- | --- |
| Web (frontend) | http://localhost:3000 |
| API | http://localhost:5036 |
| Swagger UI | http://localhost:5036/swagger |
| SQL Server | `localhost,1433` (user `sa`, password from `.env`) |

The API waits until SQL Server reports healthy before it starts. It receives its connection string as `ConnectionStrings__DefaultConnection`, which ASP.NET Core reads as `ConnectionStrings:DefaultConnection`. Database files are kept in the `sqlserver-data` volume.

Common commands:

```bash
docker compose logs -f api          # follow API logs
docker compose up -d --build api    # rebuild one service
docker compose down                 # stop everything (data is kept)
docker compose down -v              # stop and delete the database volume
```

## Local development (without Docker for the apps)

### Prerequisites

- .NET SDK 8
- Node.js 22+
- pnpm 10+
- Docker, for SQL Server

### Database only

```bash
docker compose up -d sqlserver
```

### Backend

Create `backend/ServiceDesk.Api/appsettings.Local.json` (gitignored, and loaded only in Development):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ServiceDesk;User Id=sa;Password=<MSSQL_SA_PASSWORD from .env>;TrustServerCertificate=True"
  }
}
```

Apply migrations, then run the API:

```bash
cd backend/ServiceDesk.Api
dotnet ef database update
cd ..
dotnet run --project ServiceDesk.Api --launch-profile http
```

The API runs at http://localhost:5036, with Swagger at http://localhost:5036/swagger.

### Frontend

```bash
cd frontend
pnpm install
pnpm dev
```

The app runs at http://localhost:3000 and expects the API at http://localhost:5036. Set `API_URL` to point it elsewhere. Sign in with any user, for example the seeded admin from `AdminSettings`.

The frontend is a backend-for-frontend: its server functions call the API, and the JWT is kept in an httpOnly cookie, so the browser never talks to the API directly.

| Command | Description |
| --- | --- |
| `pnpm dev` | Start the dev server on port 3000 |
| `pnpm build` | Build for production (output in `.output/`) |
| `pnpm preview` | Preview the production build |
| `pnpm check` | Run Biome lint and format checks |
| `pnpm gen:api` | Regenerate the API types from `postman/specs/servicedesk-api.json` |
| `pnpm dlx shadcn@latest add <component>` | Add a shadcn/ui component |

## Postman

This repo is connected to the **ServiceDesk** Postman workspace ([open it](https://go.postman.co/workspace/ServiceDesk~1b165bcb-c81b-46a5-a1c5-1b1017ce0a83/overview)). The binding is stored in `.postman/resources.yaml`.

| Path | What |
| --- | --- |
| `postman/specs/servicedesk-api.json` | OpenAPI spec exported from the API's Swagger |
| `postman/collections/ServiceDesk API/` | Collection generated from the spec (folders by tag) |
| `postman/environments/ServiceDesk Local.environment.yaml` | `baseUrl = http://localhost:5036` |

After changing the API, with it running and the Postman CLI logged in (`postman login`):

```bash
scripts/postman-sync.sh      # export spec → regenerate collection → push to Postman
```

Then commit `postman/` and `.postman/`.

**Auth:** send **Auth → /api/Auth/login** once. Its post-response script ([scripts/postman/login.test.js](scripts/postman/login.test.js)) saves the JWT to the environment as `bearerToken`. Every endpoint marked `[Authorize]` is generated with `Authorization: Bearer {{bearerToken}}`, so they all reuse that token. When it expires (`bearerTokenExpiresAt`), log in again.

To run the collection locally:

```bash
postman collection run "postman/collections/ServiceDesk API" \
  -e "postman/environments/ServiceDesk Local.environment.yaml"
```

## Roadmap

1. **My Work dashboard UI:** sidebar, top bar, queue tabs, request cards, SLA bars, pending actions and Due soon panels
2. **Domain and API:** Requests, Users, Departments, Categories, Approvals, Tasks, Reminders, SLA policies (EF Core with SQL Server); My Work endpoints
3. **Connect the frontend to the API**
4. **Authentication and authorization**
5. **Request create and detail pages**
6. **Real-time updates (SignalR)**
