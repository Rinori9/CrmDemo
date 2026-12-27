# Relata CRM

A CRM prototype for a software development company: clients, projects, tasks, meetings, account history,
a dashboard and role-based access, including a read-only client portal.

> **Verification status.** Read [docs/TESTING.md](docs/TESTING.md) before a demo. The solution has not yet been
> restored, fully compiled or run against SQL Server, and the EF Core migration still has to be generated
> (step 3 below).

## Technology
| Layer | Stack |
|---|---|
| API | C#, ASP.NET Core Web API (.NET 10), JWT in HttpOnly cookie |
| Data | Entity Framework Core 10 (Code First), Microsoft SQL Server |
| Web | React (JavaScript), Vite, Tailwind CSS, React Router, TanStack Query, Axios, React Hook Form, Zod, Recharts, Lucide |

## Architecture
```
CRM.API ──► CRM.Application ──► CRM.Domain
   │               ▲
   └──► CRM.Infrastructure (implements Application's interfaces)
```
Details and design decisions: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Endpoints: [docs/API.md](docs/API.md).

## Project structure
```
src/CRM.Domain          Entities, enums, business invariants
src/CRM.Application     Services (use cases), DTOs, repository and security interfaces
src/CRM.Infrastructure  DbContext, configurations, repositories, seeding, hashing, tokens
src/CRM.API             Controllers, authentication, middleware, composition root
client/                 React application
docs/                   Architecture, API, testing, presentation
```

## Setup

### Prerequisites
- .NET 10 SDK
- Node.js 22.12 or newer
- SQL Server (Developer, Express, LocalDB or a hosted instance)

### 1. Restore
```bash
dotnet restore
dotnet tool restore
```

### 2. Set secrets (stored outside the repository)
```bash
cd src/CRM.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=CrmDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
dotnet user-secrets set "Jwt:Key" "PASTE_AT_LEAST_32_RANDOM_CHARACTERS"
dotnet user-secrets set "Seed:DemoPassword" "CHOOSE_A_DEMO_PASSWORD"
cd ../..
```
- Windows integrated security: `Server=(localdb)\MSSQLLocalDB;Database=CrmDb;Trusted_Connection=True;TrustServerCertificate=True`
- Random key: `openssl rand -base64 48`, or in PowerShell 7
  `[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))`
- Demo password: at least 10 characters with upper case, lower case and a digit.
- `TrustServerCertificate=True` is for local development only.

### 3. Create the migration (once)
```bash
dotnet build
dotnet ef migrations add InitialCreate --project src/CRM.Infrastructure --startup-project src/CRM.API --output-dir Persistence/Migrations
```
Commit the generated folder. This step does not connect to the database.

### 4. Run the API
```bash
dotnet run --project src/CRM.API
```
In the `Development` environment the API applies migrations (creating the database if the login is allowed to)
and seeds demo data when the `Users` table is empty. It listens on `http://localhost:5119`.

To apply migrations yourself instead, set the `ConnectionStrings__DefaultConnection` environment variable
(`dotnet ef` does not read user secrets here) and run
`dotnet ef database update --project src/CRM.Infrastructure --startup-project src/CRM.API`.

### 5. Run the web app
```bash
cd client
npm install
npm run dev
```
Open http://localhost:5173. Vite forwards `/api` to the API (override with the `API_URL` variable).

## Demo accounts
All use the password you chose as `Seed:DemoPassword`.

| Email | Role | Sees |
|---|---|---|
| admin@crm.demo | SuperAdmin | Everything, including user management |
| manager@crm.demo | Manager | Clients, projects, tasks, meetings |
| client1@crm.demo | Client | Northwind Logistics only |
| client2@crm.demo | Client | MediCore Health only |

Seed data: 2 clients, 4 projects, 7 tasks, 4 meetings and recent activity, dated relative to the first run.

## Implemented functionality
- Login and logout, PBKDF2 password hashing, login rate limiting, server-side session revocation
- Role permissions enforced in the API, with row-level filtering for client users
- Dashboard: totals, overdue work, three charts, upcoming meetings, recent activity
- Clients: create, view, edit, delete, search, status and category filters, internal notes, history
- Projects: create, edit, delete, manager assignment, schedule, status, progress, details page
- Tasks: create, edit, delete, assign, link to client/project, priority, due date, status updates
- Meetings: schedule, edit, delete, link to client/project, status, upcoming filter
- User management (SuperAdmin): create, edit, deactivate, reset password
- Loading, empty and error states, form validation, confirmation dialogs, toasts, responsive layout

## Known limitations
- No automated tests yet (see [docs/TESTING.md](docs/TESTING.md) for the manual checklist).
- No self-service password change or e-mail reset; a SuperAdmin resets passwords.
- Sessions last 60 minutes with no refresh. Signing out ends all of that user's sessions.
- Client users are read-only. They do not see internal tasks (no project), notes or history.
- History records creation, client updates, status changes and task completion, not every edit or deletion.
  Deleting a client also deletes its history.
- No optimistic concurrency: the last save wins.
- Drop-down lists load all clients and projects; large data sets need a searchable picker.
- Production needs the web app and API behind one origin (reverse proxy) with HTTPS. The login rate limit
  is in memory and per IP address, so configure forwarded headers behind a proxy.

## Roadmap
1. Integration tests for permissions and workflows, then CI
2. Refresh tokens, password change and reset, optional MFA
3. Optimistic concurrency and a full audit log with soft delete
4. Contacts per client, sales pipeline, file attachments
5. E-mail and calendar integration, reminders
6. Reporting and export
