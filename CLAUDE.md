# CLAUDE.md

Guidance for AI coding assistants working in this repository.

## Project

ServiceDesk is a help desk app. Its main screen is the **My Work** dashboard: queues, request cards with SLA bars, pending actions and Due soon. This is a monorepo with a single git repo at the root.

- `backend/`: ASP.NET Core 8 Web API (`ServiceDesk.Api`) in `ServiceDesk.sln`
- `frontend/`: TanStack Start (React 19) app
- `docker-compose.yml`: `sqlserver` (SQL Server 2022), `api` (container port 8080, mapped to host port 5036) and `web` (port 3000)

Both apps are still close to their templates. Replace the template code (`WeatherForecast`, `src/routes/demo/*`, `demo.*` files) as real features land.

## Commands

### Docker (run from the repo root)

```bash
cp .env.example .env               # first time only
docker compose up -d --build       # whole stack
docker compose up -d sqlserver     # database only, for local dev
```

### Backend (run from `backend/`)

```bash
dotnet build
dotnet run --project ServiceDesk.Api --launch-profile http   # http://localhost:5036, Swagger at /swagger
dotnet test                                                   # once test projects exist
```

### Frontend (run from `frontend/`; use pnpm, not npm or yarn)

```bash
pnpm install
pnpm dev          # http://localhost:3000
pnpm build
pnpm check        # Biome lint + format; run before finishing a change
npx tsc --noEmit  # type-check
pnpm gen:api      # regenerate src/lib/api/schema.d.ts from postman/specs/servicedesk-api.json
pnpm dlx shadcn@latest add <component>
```

### Postman (run from the repo root)

```bash
scripts/postman-sync.sh   # after any API change: export the OpenAPI spec, regenerate the collection, push to the ServiceDesk workspace
```

- `postman/` and `.postman/` are managed by the Postman CLI. Don't hand-edit the generated collection; change the API (and its Swagger annotations) and resync.
- Auth in the collection comes from the OpenAPI spec: `Swagger/AuthorizeOperationFilter.cs` marks `[Authorize]` endpoints with the Bearer scheme, and the generator gives them `{{bearerToken}}`. Postman-only scripts live in `scripts/postman/` and are attached by `postman-sync.sh` (`attach_script`). The login script sets `bearerToken`. If you rename the login endpoint, update the `attach_script` path.
- Pushes use the default strategy (create and update only). Never use `--push-strategy force-sync` without asking, because it deletes cloud entities.

## Configuration

- The connection string is `ConnectionStrings:DefaultConnection`. In Docker it is set by an environment variable in `docker-compose.yml`. Locally it comes from `backend/ServiceDesk.Api/appsettings.Local.json`, which `Program.cs` loads in Development only. That file is gitignored and excluded from Docker builds.
- Never commit secrets or put passwords in committed `appsettings*.json` files. `.env` and `appsettings.Local.json` are gitignored, and `.env.example` is the template.
- Inside the compose network, the frontend reaches the API at `API_URL=http://api:8080`.

## Frontend conventions

- **API access is server-side only (BFF).** The browser never calls the .NET API and never sees the JWT:
  - Server functions in `src/server/` (`createServerFn`) call the API through the typed client `createApiClient()` (`src/lib/api/client.ts`, base URL `API_URL`, default `http://localhost:5036`).
  - The JWT lives in the httpOnly cookie `sd_session` (`src/server/session.ts`). Use `getAuthedApiClient()` for authenticated calls and `throwApiError(response)` for failures: 401 clears the cookie and redirects to `/login`, 403 and others throw for the route's `errorComponent`.
  - Don't add CORS to the API or call it from components.
- **API types are generated.** `src/lib/api/schema.d.ts` comes from the OpenAPI spec (`pnpm gen:api`; `scripts/postman-sync.sh` also runs it). Never edit it by hand. Use the aliases in `src/lib/api/types.ts`. To change a type, change the C# DTO, then resync.
- **Auth guard:** pages that need a signed-in user go under `src/routes/_authed/`. The layout's `beforeLoad` loads the profile, redirects to `/login?redirect=…` if there's none, and puts `user` in the route context.
- **Routing:** file-based routes in `src/routes/`. `src/routeTree.gen.ts` is generated, so never edit it by hand.
- **Imports:** use the `#/` alias, which maps to `src/` (e.g. `#/components/ui/button`, `#/lib/utils`).
- **UI:** shadcn/ui ("new-york" style, zinc base, CSS variables) lives in `src/components/ui/`. Add components with the shadcn CLI rather than writing them by hand. Icons come from `lucide-react`.
- **Styling:** Tailwind v4, configured in CSS (`src/styles.css`). There is no `tailwind.config` file. Use `cn()` from `#/lib/utils` to merge classes.
- **Forms:** TanStack Form with Zod validation.
- **Formatting:** Biome, with tabs and double quotes. The React Compiler is enabled, so avoid manual `useMemo`/`useCallback` unless they are actually needed.

## Backend conventions

- Nullable reference types and implicit usings are enabled; keep the build warning-free.
- Use controllers (`AddControllers`) under `Controllers/`, with routes under `/api/...`.
- Use EF Core with SQL Server for data access. Expose DTOs from the API, never EF entities.

## Domain glossary

- **Request:** a ticket with ID format `SUP-######`. It has a title, a category path (e.g. Human Resources » Benefits), a requester and department, a priority (Critical, Urgent, High, Medium, Low), an owner or agent, and a last-updated time.
- **SLA:** two timers per request, **First Response** (F. Resp.) and **Resolution** (Res.). Each one is met, running (time left), or breached.
- **Queues:** Waiting for me, Assigned to me, Approvals, Tasks, Unassigned, Collaborations.
- **Pending actions:** an Approval (approve or reject), a Task (complete) or a Reminder (postpone or mute) attached to a request.
- **Participations:** requests where the user is involved but is not the owner.
- **Due soon:** upcoming dated events such as "Waiting for a date".

## Git

- One repo at the root; `main` tracks `origin/main` on GitHub.
- Do not commit build outputs (`bin/`, `obj/`, `.output/`, `node_modules/`, `.tanstack/`) or `.env`. The root `.gitignore` covers them.
