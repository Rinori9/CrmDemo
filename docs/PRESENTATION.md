# Relata CRM — prototype overview

## The problem
A software company needs one place to see who its clients are, what is being built for them, who owns the
next step and what has happened on the account.

## What the prototype covers
- Clients with status, contacts, notes and history
- Projects with owner, deadline and progress
- Tasks and meetings linked to clients and projects
- A dashboard for workload and upcoming dates
- A client portal where each customer sees only their own work

## Suggested demo (10 minutes)
1. **Manager:** dashboard, then open a client and show its history.
2. Create a project, add a task and schedule a meeting; return to the dashboard.
3. Move the task to Done and show it in the client's history.
4. **Client:** sign in as client1 and show the reduced, read-only view.
5. **SuperAdmin:** create a user and deactivate an account.

## Architecture in one minute
React single-page app → ASP.NET Core API → SQL Server. The backend follows Clean/Hexagonal layering:
business rules do not depend on the web framework or the database, so either can change independently.

## Security highlights
HttpOnly cookie sessions that can be revoked, hashed passwords, login rate limiting, CSRF protection,
and permissions checked on the server for every request.

## Honest scope
This is a prototype. Next steps are automated tests, password self-service, a fuller audit trail and
production deployment.
