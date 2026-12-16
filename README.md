# APNA SATHI

APNA SATHI is a Hindi/English, mobile-first public-service platform for Bareilly and rural communities.

## Projects

- `src/app` — Angular 20 standalone/PWA frontend
- `ApnaSathi.API` — ASP.NET Core 8 REST API
- `ApnaSathi.Application` — application contracts and validation dependencies
- `ApnaSathi.Domain` — domain entities
- `ApnaSathi.Infrastructure` — EF Core SQL Server context and migrations
- `ApnaSathi.SqliteMigrations` — separate EF Core SQLite migration history
- `ApnaSathi.Tests` — xUnit test project

## Frontend setup

```powershell
npm install
npm start
```

Open `http://localhost:4200`.

Build:

```powershell
npm run build
npm test
```

PWA production output is in `dist/`.

## Backend setup

Development uses SQLite by default, so no SQL Server installation is required. Registration data is stored in `ApnaSathi.API/App_Data/apna-sathi.db`; the API applies SQLite migrations automatically in Development. This file is local and ignored by Git.

```powershell
dotnet restore ApnaSathi.sln
dotnet run --project ApnaSathi.API --launch-profile http
```

Swagger: `https://localhost:<port>/swagger`

The development launch profile uses `http://localhost:5282/swagger`. Start Angular and the API in separate terminals. To use SQL Server instead, set `DatabaseProvider` to `SqlServer` and configure `ConnectionStrings:Default` using user secrets or environment variables. Apply its migrations with:

```powershell
dotnet ef database update --project ApnaSathi.Infrastructure --startup-project ApnaSathi.API
```

SQLite and SQL Server use separate migration histories; switching providers does not copy data between them. The assistant uses a clearly labelled rule-based provider; it is not a live LLM.

## Voice-first MVP

- Browser speech recognition is used only when the browser supports it; the transcript stays editable and is never auto-submitted.
- Hindi/Hinglish intent detection supports income, expenses, lending, borrowing, repayments, reminders, monthly expense summaries, outstanding loans and today's tasks.
- Financial and reminder actions are stored as owner-scoped drafts. The user can edit, approve or cancel them; writes occur only after explicit approval.
- Each executed action has a unique source ID and a unique approval record, preventing duplicate ledger/loan/reminder writes on retries.
- The server does not store raw audio or conversation transcripts. The current language model provider is deterministic and mock; no external AI or hosted speech provider is configured.
- The reminder worker checks due reminders every 30 seconds and creates private in-app notifications. It does not send push notifications or SMS.

Example local URLs:

- Web app: `http://localhost:4200`
- Swagger: `http://localhost:5282/swagger`

For SQL Server deployments, review and back up the target database before applying migrations. SQLite development data stays in the local file and is not shared across machines.

JWT key example:

```powershell
dotnet user-secrets init --project ApnaSathi.API
dotnet user-secrets set "Jwt:Key" "<32+-character-random-secret>" --project ApnaSathi.API
dotnet user-secrets set "ConnectionStrings:Default" "<SQL Server connection>" --project ApnaSathi.API
```

For SQL scripts, use `database/ApnaSathi.sql` or:

```powershell
dotnet ef migrations script --project ApnaSathi.Infrastructure --startup-project ApnaSathi.API --idempotent --output database/ApnaSathi.sql
```

## API surface

- `POST api/v1/auth/register`
- `POST api/v1/auth/login`
- `POST api/v1/auth/refresh`
- `POST api/v1/auth/logout`
- `GET/PUT api/v1/profile/me` (authenticated, own profile only)
- `GET/PUT api/v1/preferences/me` (authenticated, own language, onboarding and consent-based personalization preferences)
- `GET api/v1/assistant/capabilities` (provider availability; does not claim unsupported browser features)
- `POST api/v1/assistant/messages` (authenticated, deterministic Hindi/Hinglish intent provider; does not retain prompts)
- `PUT api/v1/assistant/actions/{id}` (edit an owner-scoped pending action)
- `POST api/v1/assistant/actions/{id}/approve` (approve or cancel; execution is idempotent)
- `GET api/v1/mandi-prices`
- `GET api/v1/jobs`
- `GET api/v1/government-schemes`
- `GET api/v1/local-services`
- `GET api/v1/transactions/categories` (authenticated category list)
- `GET/POST api/v1/transactions`, `DELETE api/v1/transactions/{id}` (authenticated, owner-scoped; GET accepts `fromDate`/`toDate`)
- `POST api/v1/ai/assist` (authenticated mock interface)
- `GET api/v1/life/today` (authenticated, owner-scoped Aaj Ka Din summary)
- `GET/POST api/v1/life/tasks`, `PATCH api/v1/life/tasks/{id}/complete`, `DELETE api/v1/life/tasks/{id}` (authenticated private tasks)
- `GET/POST api/v1/life/reminders`, `PATCH api/v1/life/reminders/{id}/status` (authenticated private reminders)
- `GET api/v1/life/loans` and `GET api/v1/life/loans/{id}/repayments` (owner-scoped lending history)
- `GET api/v1/life/notifications`, `PATCH api/v1/life/notifications/{id}/read` (owner-scoped in-app reminders)
- `GET/PUT api/v1/life/memories` and `DELETE api/v1/life/memories/{key}` (explicitly saved private memories)
- `GET/POST api/v1/life/documents` (private document metadata; no document number or file content is stored)
- `POST api/v1/life/family` (owner-created private family circle)
- `POST api/v1/assistant/actions/{id}/approve` (explicit approval or rejection for mock assistant ledger actions)

## Public, user and admin experiences

- Public site: `/` is the Hindi-first landing page shown on initial load; `/about`, `/features`, `/how-it-works`, `/voice-demo`, `/login`, `/register`, `/forgot-password`, `/privacy`, `/terms`, and `/support` use its separate layout and do not request private user records.
- Authenticated app: `/app/dashboard`, `/app/assistant`, `/app/ledger`, `/app/transactions`, `/app/loans`, `/app/reminders`, `/app/tasks`, `/app/contacts`, `/app/memory`, `/app/reports`, `/app/farmer`, `/app/jobs`, `/app/schemes`, `/app/local-services`, `/app/family`, `/app/documents`, `/app/profile`, and `/app/settings`. Existing dashboard content is reused without redesign; the old `/dashboard` URL redirects to `/app/dashboard`.
- Admin: `/admin/dashboard`, `/admin/users`, `/admin/roles`, `/admin/permissions`, `/admin/content`, `/admin/jobs`, `/admin/services`, `/admin/schemes`, `/admin/farmer`, `/admin/ai-monitoring`, `/admin/support`, `/admin/notifications`, `/admin/system`, and `/admin/audit-logs`.
- Implemented admin API endpoints are `/api/admin/session`, `/api/admin/dashboard`, `/api/admin/users`, `/api/admin/users/{id}/status`, `/api/admin/users/{id}/roles`, `/api/admin/roles`, and `/api/admin/audit-logs`. Each endpoint uses the server-side `AdminOnly` policy. User listings omit password hashes and financial/conversation details; administrator account and role changes are written to `AuditLogs`.
- Public registration accepts only the existing non-admin user types. Active-account state is rechecked for authenticated requests; refresh tokens are revoked when an account is suspended. Admin access is based on the database role, not frontend state. A trusted operator must provision the first administrator directly; there is no public admin bootstrap or MFA workflow.
- Admin dashboard metrics include database-backed user counts, new registrations, conversation counts (count only), unverified job listings and database connectivity. AI cost and provider health are explicitly reported as unconfigured rather than estimated.

The admin navigation and routes for permissions, public content, job/service/scheme/farmer moderation, AI monitoring, support, notifications and broader system management are scaffolds only; their APIs and workflows are not implemented. User routes for contacts, reports and settings are also incomplete; several other user areas have APIs but do not yet have dedicated management screens. Password recovery, legal-reviewed privacy/terms content, support submission, document uploads, MFA, permission-level policies, deletion requests and admin activity detail views remain incomplete. Do not treat these scaffolds as production-ready features.

## Security assumptions

- Passwords use PBKDF2-SHA256 with 100,000 iterations and unique salt.
- Access tokens are short-lived (15 minutes) and not placed in browser storage.
- Refresh tokens are stored only as SHA-256 hashes, presented through HttpOnly, Secure, SameSite=Strict cookies, and rotated/revoked.
- Frontend route and role guards are UX only; every backend action authorizes independently.
- Personal transactions require JWT ownership checks.
- Assistant drafts, approvals, reminders, loans, repayments and notifications are scoped to the authenticated user; user IDs are derived from JWT claims.
- Action previews are not executed until explicit approval; rejected/cancelled drafts do not write ledger data.
- CORS is allowlisted; secrets belong in environment variables or user secrets.
- HTTPS and rate limits are required in deployment.
- Uploads must remain outside public webroot and validate MIME type and size (file storage integration is documented, not production-connected).
- Mandi/weather, AI, PDF/Excel, and live location integrations require real provider credentials. Demo values are clearly labeled.
- Government scheme data must be sourced from and verified against official portals.

## Data and integrations

The EF Core migration history is under `ApnaSathi.Infrastructure/Migrations`; apply it with the command above. `database/ApnaSathi.sql` is a generated SQL snapshot and should be regenerated from the current migration history before using it for deployment. Live mandi/weather, external AI, server speech, SMS/push, OCR, and PDF/Excel providers are not configured; no provider keys are stored in Angular.

## Current MVP boundaries

- Speech recognition and speech playback depend on browser support. The server speech provider interfaces currently report unavailable; no speech accuracy claim is made.
- The assistant is rules-based, not an LLM. Contact resolution requires an unambiguous exact name; ambiguous repayment drafts are not created.
- Natural-language date extraction currently handles today/tomorrow and simple clock times; unclear or past reminder times are rejected for clarification.
- Payment transfers, government form submissions, messaging, encrypted document-file storage, family invitations/sharing, and external provider calls are not implemented.
