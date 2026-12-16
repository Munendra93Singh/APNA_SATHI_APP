# APNA SATHI 2.0: Existing Architecture and Upgrade Plan

## Architecture discovered

| Area | Existing implementation | Reusable foundation |
|---|---|---|
| Web client | Angular 20 standalone components, strict TypeScript, lazy routes, RxJS, signals, Bootstrap 5, Hindi/English translation pipe, service worker | `src/app/core`, `src/app/features`, shared header/sidebar/footer, `LanguageService`, `ApiService` |
| Identity | ASP.NET Core 8 auth endpoints; PBKDF2 password hashes; short-lived JWT kept in client memory; HttpOnly refresh cookie with rotation; protected profile routes/API | `AuthController`, `AuthService`, auth interceptor and guard, profile endpoints |
| API | ASP.NET Core controllers, consistent response envelope, CORS allowlist, rate limits, exception middleware, Swagger | `ApnaSathi.API` and existing API response/error conventions |
| Domain/data | EF Core 8 context with SQLite for local development and SQL Server as an optional provider; provider-specific migration histories | `ApnaSathi.Domain`, `ApnaSathi.Infrastructure`, `ApnaSathi.SqliteMigrations` |
| Existing features | Dashboard, farmer, jobs, household, government schemes, local services, profile and assistant screens; public-data and owner-scoped transaction APIs | Feature routes and existing API endpoints; preserve route and API compatibility |
| Tests | Angular/Karma and xUnit test projects | Existing build/test runners and test projects |

## Current boundaries and known gaps

- Several feature screens are still UI-only. A visible control is not proof of persistence or a live integration.
- Mandi values on the original dashboard are explicitly demo content; the database/API has no configured verified live provider.
- The Household ledger is connected to owner-scoped SQL transactions and displays monthly totals. The assistant can also create income/expense, lending/borrowing, repayment and reminder drafts.
- The assistant uses a deterministic Hindi/Hinglish intent provider, not a live LLM. Browser speech recognition/playback is optional and device-dependent; server speech provider interfaces report unavailable.
- Conversation prompts and raw audio are not persisted. Structured action drafts and one-time approval decisions are persisted; financial/reminder writes happen only after explicit approval and link uniquely to the originating action.
- Tasks, reminders, loan/repayment queries, daily summaries, private document metadata, memories and family-group creation APIs exist. Family invitations/sharing, secure file storage, insight generation and notification preferences are not yet implemented.
- Reminder worker creates private in-app notifications for due reminders every 30 seconds; SMS/push delivery is not configured.
- Preferences support onboarding language and consent-based persona interests. Interests prioritize dashboard actions only; they do not grant authorization. Disabling personalization clears the saved interests.
- Existing `Roles`/`UserRoles` are authorization data. User-selected interests/personas must be stored separately and must never grant authorization.
- SQL Server data uses ownership checks in profile, ledger, action, reminder, loan, memory and document metadata endpoints. Private resource owners derive from JWT claims, not request payloads.
- Development defaults to a local SQLite file at `ApnaSathi.API/App_Data/apna-sathi.db`, with its own migrations applied at startup. SQL Server remains an optional provider with its existing migration history; production must supply a managed SQL Server connection and secret-managed JWT key. Switching providers does not copy data.
- The current deployment setup is development-oriented. Public beta requires independent privacy, security, backup, monitoring, accessibility, and operational gates.

## Upgrade decisions

1. Extend the existing projects and migrations; do not create a parallel application or rename existing tables.
2. Keep public/reference data separate from user-owned personal records.
3. Keep persona interests in a user-preference model, separate from security roles.
4. Add private-resource endpoints with claim-derived ownership and focused authorization tests.
5. Keep intent detection behind `ILanguageModelProvider` and speech behind replaceable provider interfaces. The current rule-based provider cannot issue database queries.
6. Require explicit confirmation before executing a proposed action. Approval is owner-scoped, recorded separately, and source-linked writes use unique filtered indexes to block duplicate execution.
7. Prefer verified provider records. Empty/unavailable integrations should produce clear empty or mock states rather than fabricated live data.
8. Keep file storage outside the web root; do not store Aadhaar/PAN numbers or upload sensitive documents by default.

## Staged implementation plan

1. **Architecture and inventory** — document current implementation, reuse, gaps, boundaries, and migration strategy. (This document.)
2. **Personalization and onboarding** — implemented and smoke-tested: consent-aware preferences and selected personas prioritize dashboard actions without changing authorization. Preferences are stored per authenticated user; unsupported personas are rejected.
3. **Assistant and voice** — MVP implemented: optional browser speech, transcript review, deterministic Hindi/Hinglish extraction, structured action previews, edit/cancel/approve, owner-scoped summaries and recorded approvals. Prompts/audio are not stored. External AI and server speech providers remain unconfigured.
4. **Life ledger and Aaj Ka Din** — MVP implemented for transactions, loans, repayments, reminders, private tasks, due notifications and daily summaries. Existing transaction list editing, budgeting/charts, reminder preference controls and push delivery remain.
5. **Memory and family** — add explicit consent, user review/edit/delete/export, family membership roles, sharing controls, and revocation tests.
6. **Documents and insights** — add private metadata and expiry reminders first; gate file storage behind validation, access controls, retention and encryption decisions.
7. **Opportunities** — connect listings to verified sources, filters and reporting; keep unverified entries hidden from public search.
8. **Provider integrations** — integrate backend-only AI, weather and market providers after credentials, official sources and rate/retention terms are available.
9. **Hardening and QA** — threat model, authorization/privacy tests, integration tests, security configuration, performance and accessibility verification.
10. **Beta readiness** — privacy/terms drafts, consent/retention, backup/recovery, monitoring, feedback, moderation and deployment gates. No public release before security and operational checks pass.

## Master prompt functionality audit

The following items remain before the broader product vision or public beta can be considered complete:

- **Ledger and daily planning:** income/expense transactions, lending/borrowing, repayments, pending-loan summaries, tasks, reminders and in-app due notifications use owner-scoped SQL. Add general transaction edit workflows, detailed reports/charts and notification preferences.
- **Memory and family:** provide user-managed saved context, conversation export/deletion and retention controls; implement private family groups, invitations, sharing permissions and revocation.
- **Documents and insights:** add private document metadata, expiry reminders, validated encrypted storage only after retention/access controls are decided, and explainable insights based on actual records.
- **Voice/AI integrations:** provider interfaces exist; rule-based intent detection is not a real LLM. Add a configured, evaluated speech/AI provider only after privacy, retention and quality review. Browser speech capability remains device-specific.
- **Verified opportunities and integrations:** verify listing sources and fraud reporting; connect weather and mandi only to approved, verified providers. No live AI, server speech, weather or market provider is currently configured.
- **Product and beta readiness:** finish a consistent accessible mobile design across modules, privacy/terms and consent/retention materials, account export/deletion, backup/recovery, monitoring, privacy-controlled analytics, feedback/support, demo data and moderation.
- **Quality gates:** add end-to-end authorization/privacy tests, threat-model review, accessibility/performance checks, and reduce the Angular initial bundle below its configured 500 KB warning threshold before release.

Do not treat these gaps as delivered functionality. Assistant actions currently support only the documented ledger/loan/reminder workflows after explicit approval. It does not submit forms, make payments, message contacts, or call a live AI provider. Hindi/Hinglish extraction is heuristic and has only focused unit fixtures, not a real-user accuracy evaluation.

## Migration and compatibility policy

- Additive EF Core migrations only. Review generated SQL before applying it to any database with real data.
- Existing API routes and frontend paths remain available while features are upgraded.
- Each new feature should include its DTOs, validation, owner checks, empty/error states, focused tests and setup documentation.
- A milestone is complete only after the relevant frontend/backend builds and tests pass; provider-dependent work remains explicitly marked unavailable until tested with the provider.
