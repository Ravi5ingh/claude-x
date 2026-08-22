# Gym Scheduler (v1)

Manages gym training bookings for one trainer and their customers.

- **Trainer**: logs in with email/password, manages products, records sessions and
  payments, and can pull up a QR code per customer.
- **Customer**: no login. Scans their QR code to open a portal page showing their
  session history, payment history, and sessions remaining. The link is a v4 GUID -
  unguessable, but not authenticated (anyone holding the link can view it).

## Stack

- Backend: ASP.NET Core (.NET 10) Web API, EF Core, SQL Server LocalDB, JWT auth.
- Frontend: Angular 20 (standalone components), client-side QR generation (`qrcode`).

## Running it

**Backend** (from `backend/GymScheduler.Api`):

```bash
dotnet run --urls http://localhost:5080
```

First run creates the database (`GymSchedulerDb` on `(localdb)\mssqllocaldb`) and
seeds the one trainer account, printing its password to the console **once**. If
you've lost it, delete the `TrainerUsers` row and restart to reseed, or hit
`PUT /api/auth/change-password` while logged in.

**Frontend** (from `frontend`):

```bash
npm install   # first time only
npx ng serve --port 4200
```

Then open http://localhost:4200.

## Security notes (v1)

- Trainer password: PBKDF2-hashed (`Microsoft.AspNetCore.Identity.PasswordHasher`),
  never stored or logged in plaintext after the initial seed message.
- JWT: HMAC-SHA256, 8-hour expiry, signed with a key read from `C:\Auth\gym-scheduler.json`
  (top-level `JwtKey` field) - entirely outside the repo, never committed to source.
  The API fails fast at startup if that file is missing.
- No public registration endpoint. There is exactly one trainer account.
- Customer portal: unauthenticated by design, secured only by the GUID being
  unguessable. Static per customer in v1 - no revoke/rotate yet. Treat a leaked
  portal link like a leaked bearer token for that one customer's data.
- CORS is locked to `http://localhost:4200` (see `AllowedOrigins` in
  `appsettings.json`) - update before deploying anywhere else.

## Known v1 gaps (deliberately deferred)

- No delete-customer button in the UI (the API supports it: `DELETE /api/customers/{id}`).
- No QR link rotation/revocation.
- No refresh tokens - trainer just logs back in after 8 hours.
- No production deploy config (CORS origin, connection string, JWT key all assume
  local dev).
