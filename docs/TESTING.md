# Testing

## What was checked when the code was written
| Check | Result |
|---|---|
| `CRM.Domain`, `CRM.Application`, API controllers, middleware, current-user adapter compile (.NET 10) | Passed |
| Remaining backend files (EF Core, JWT, `Program.cs`) | **Not compiled**: NuGet was unreachable. Only missing-package errors were reported; code using those packages is unverified |
| `npm run build` | Passed (Vite warns that the main bundle is over 500 kB) |
| Browser click-through against a **faked** API (sign in/out, pages, main forms, client menu, 390 px width) | Passed, no console errors |
| EF Core migration, SQL Server, real API behaviour and permissions | **Not tested** |
| Automated tests | None written |

## Manual checklist after setup
Workflows (as manager@crm.demo)
1. Create a client, edit its status, and check the History tab.
2. Create a project for it; try a deadline before the start date (must be refused).
3. Add a task and a meeting from the project page; set the task to Done; check the dashboard totals.
4. Search and filter each list.
5. Delete the project, then the client.

Permissions
1. client1: only Northwind data, no create/edit/delete buttons, no notes.
2. client1: open a MediCore project or client URL (copy it while signed in as manager): "not found".
3. client1: in the browser console, run the snippet below: expect 403.
```js
fetch('/api/clients', { method: 'POST', headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' }, body: JSON.stringify({ companyName: 'x', contactPerson: 'x', email: 'x@example.com' }) }).then(r => r.status)
```
4. manager: `/users` is not in the menu and `fetch('/api/users').then(r => r.status)` gives 403.

Security
1. The `crm_auth` cookie is HttpOnly and local/session storage holds no token.
2. As admin, deactivate the manager while they are signed in elsewhere: their next action returns to sign-in.
3. More than 10 logins in a minute return 429.
