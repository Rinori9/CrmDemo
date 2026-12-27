# API reference
Base path `/api`. JSON with camelCase names; enums as strings. Authentication is the `crm_auth` cookie.
Every `POST`, `PUT`, `PATCH` and `DELETE` needs the header `X-Requested-With: XMLHttpRequest`.

Errors use `application/problem+json`: 400 validation, 401 not signed in, 403 role not allowed,
404 missing or not visible to you, 409 conflict, 429 too many logins.

Lists accept `page`, `pageSize` (max 100) and `search`, and return `{ items, total, page, pageSize }`.

Access: **A** anonymous, **U** any signed-in user (clients see only their own data), **S** SuperAdmin or Manager,
**SA** SuperAdmin.

| Method and path | Access | Notes |
|---|---|---|
| POST /auth/login | A | `{ email, password }`; sets the cookie |
| POST /auth/logout | U | revokes sessions |
| GET /auth/me | U | current user |
| GET /users | SA | list |
| GET /users/assignable | S | active staff |
| POST /users | SA | `{ fullName, email, password, role, clientId }` |
| PUT /users/{id} | SA | `{ fullName, email, role, clientId, isActive }` |
| PUT /users/{id}/password | SA | `{ password }` |
| GET /clients | U | filters `status`, `category` |
| GET /clients/lookup | S | id and name |
| GET /clients/categories | U | distinct categories |
| GET /clients/{id} | U | notes hidden from clients |
| GET /clients/{id}/activities | S | latest 100 |
| POST /clients, PUT and DELETE /clients/{id} | S | `{ companyName, contactPerson, email, phone, address, businessCategory, status, notes }` |
| GET /projects | U | filters `status`, `clientId` |
| GET /projects/lookup | S | |
| GET /projects/{id} | U | |
| POST /projects, PUT and DELETE /projects/{id} | S | `{ clientId, managerId, name, description, startDate, deadline, status, progress }` |
| GET /tasks | U | filters `status`, `priority`, `projectId`, `clientId`, `assigneeId` |
| POST /tasks, PUT and DELETE /tasks/{id} | S | `{ title, description, clientId, projectId, assigneeId, priority, dueDate, status }` |
| PATCH /tasks/{id}/status | S | `{ status }` |
| GET /meetings | U | filters `status`, `clientId`, `projectId`, `upcoming` |
| POST /meetings, PUT and DELETE /meetings/{id} | S | `{ clientId, projectId, title, description, startsAt, durationMinutes, status }` |
| GET /dashboard | U | scoped to the caller |

Values: client status `Lead|Active|Inactive`; project status `Planning|InProgress|OnHold|Completed|Cancelled`;
task status `Todo|InProgress|Review|Done`; priority `Low|Medium|High|Critical`;
meeting status `Scheduled|Completed|Cancelled`.
