# Testing & Verification

## Project verification status

The CRM prototype has been implemented with a React frontend and an ASP.NET Core Web API backend using a layered architecture.

The following checks and implementation details have been reviewed during development:

| Check | Status |
|---|---|
| Domain and Application layers | Implemented |
| API controllers and middleware | Implemented |
| Entity Framework Core configuration | Implemented |
| JWT authentication and authorization | Implemented |
| Role-based access control | Implemented |
| React frontend | Build previously passed |
| Client management | Implemented |
| Project management | Implemented |
| Task management | Implemented |
| Meeting management | Implemented |
| Client activity history | Implemented |
| Database migration | Initial migration generated |
| SQL Server integration | Requires final runtime verification |
| End-to-end testing against the real API | Requires verification |
| Automated test suite | Not included |

## Manual testing checklist

The following workflows should be verified using the configured SQL Server database and demo accounts.

### Authentication
- Sign in with valid credentials.
- Reject invalid credentials.
- Sign out successfully.
- Verify that authentication uses an HttpOnly cookie.
- Verify that unauthorized requests are rejected.

### Client management
- Create a new client.
- View client details.
- Edit client information and status.
- Search and filter clients.
- Verify that changes appear in the client activity history.
- Delete a client.

### Project management
- Create a project linked to a client.
- Assign a project manager.
- Update project status and progress.
- Validate project deadlines.
- Verify that a deadline before the start date is rejected.
- Delete a project.

### Task management
- Create and assign tasks.
- Update task priority and status.
- Set a task to Done.
- Verify task information on the dashboard.

### Meeting management
- Schedule a meeting.
- Link it to a client and project.
- Update meeting details and status.
- Verify upcoming meetings on the dashboard.

### Dashboard
- Verify client statistics.
- Verify active project counts.
- Verify task status statistics.
- Verify upcoming meetings.
- Confirm that dashboard information reflects database changes.

## Authorization and security verification

The application implements role-based access for:

- **SuperAdmin:** Full administrative access.
- **Manager:** Management of clients, projects, tasks and meetings.
- **Client:** Access limited to their own profile and authorized project information.

The following security checks should be performed:

1. Verify that clients cannot access other clients' information.
2. Verify that clients cannot create, edit or delete administrative records.
3. Verify that managers cannot manage SuperAdmin accounts.
4. Verify that protected API endpoints enforce authorization on the server.
5. Verify that JWT tokens are not stored in localStorage or sessionStorage.
6. Verify that sensitive configuration values are loaded through ASP.NET Core User Secrets during development.

## Build and runtime verification

Before the demonstration:

1. Restore backend dependencies using `dotnet restore`.
2. Build the solution using `dotnet build`.
3. Verify that the SQL Server connection is working.
4. Apply the existing EF Core migration using `Update-Database` or `dotnet ef database update`.
5. Configure the required User Secrets.
6. Start the backend API.
7. Start the React frontend using `npm run dev`.
8. Verify the main workflows through the browser.

## Known limitations

This is a demonstrative CRM prototype, not a production-ready implementation.

The following features are outside the current prototype scope:

- AI integrations and automation.
- Grant management and grant matching.
- Partner portal and referral commissions.
- ARBK business data integration.
- External communication and marketing integrations.
- Invoicing and subscription management.
- Automated end-to-end test coverage.

These features may be considered in future development phases.