# Architecture

## Layers
| Project | Responsibility | Depends on |
|---|---|---|
| CRM.Domain | Entities and invariants (schedule, progress, task completion, role/company link) | nothing |
| CRM.Application | Use cases, DTOs, authorization scope, interfaces ("ports") | Domain |
| CRM.Infrastructure | EF Core, repositories, password hashing, JWT creation ("adapters") | Application |
| CRM.API | HTTP, cookie authentication, error mapping, wiring | Application, Infrastructure |

A request flows: controller → service → repository → DbContext. Controllers hold no business logic;
repositories only query and persist; services decide who may do what.

## Data model
```
Roles 1─* Users *─0..1 Clients
Clients 1─* Projects *─1 Users (manager)
Clients 1─* Tasks *─0..1 Projects ;  Tasks *─1 Users (assignee)
Clients 1─* Meetings *─0..1 Projects
Clients 1─* ClientActivities *─1 Users
```
Indexes cover unique email and role name, foreign keys (EF default), and the columns used to sort and filter.

## Decisions
- **One `UnitOfWork` per request.** A change and its history entry are saved in one transaction.
- **No cascade deletes.** All foreign keys restrict; repositories delete related rows explicitly. This avoids
  SQL Server's multiple-cascade-path error and makes destructive behaviour visible in code.
- **Authorization in two places.** Role attributes on controllers, and `ClientScope` in services and queries
  so a client can only ever read their company's rows. Other companies' records return 404, not 403.
- **Cookie-only JWT.** `HttpOnly`, `SameSite=Strict`, `Secure` outside local development. The browser code never
  sees the token. State-changing requests also need the `X-Requested-With` header (CSRF defence).
- **Revocable sessions.** Each token carries the user's security stamp, checked on every request. Logout,
  deactivation, role change and password reset rotate it. The cost is one user query per request.
- **Staff and client accounts cannot be converted**, which keeps ownership and history consistent.
- **UTC storage** for timestamps; `date` columns for calendar dates so they never shift between time zones.
- **Enums stored as text** for readable data and safe reordering.
- **Server state in TanStack Query.** After a write all queries are refreshed: simple and always consistent,
  at the price of a few extra requests.
