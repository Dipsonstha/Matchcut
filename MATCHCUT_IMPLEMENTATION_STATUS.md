# MatchCut — Implementation Status

**Date:** 2026-08-05
**Phase:** Frontend prototype complete → moving into backend implementation

---

## 1. Project Overview

### Purpose

MatchCut is a decision layer for movie streaming. It doesn't compete with Netflix,
Prime Video, or any other service on catalog size — it sits above the services a
person already subscribes to and answers one question fast: **"What should I watch,
right now, given how much time I have and how I feel?"** The product's promise is
explicitly *"Stop searching. Start watching"* — reducing decision fatigue, not
building another content library.

### Target Users

- People who subscribe to 2+ streaming services and routinely spend more time
  browsing than watching ("decision fatigue" is the named problem, not content
  discovery in the abstract).
- Solo deciders (the core Home → Quick Filter → Results loop) and small groups
  deciding together (Group Quick Pick — a lightweight, session-code-based joint
  decision flow, not a social network).
- Users who want a session grounded in what they *can actually watch* — the product
  will not recommend a title unavailable on any service the user subscribes to.

### Business Goal

Phase 1 is decision-fatigue reduction as the wedge (free, fast, high-frequency
utility) with monetization layered on top once usage is established:
sponsored/featured placements and banner advertising first (Phase 1 monetization,
see §"What Still Needs To Be Built → Monetization"), with premium subscription
tiers explicitly deferred to a future phase but architected for from day one.

### Current Project Scope

A production-track rebuild is underway: the original PRD/UI-spec/Figma-driven
prototype (fully built on local mock data) is being wired to a real backend built
on an existing ASP.NET Core CMS (`CMSEngineV2`) rather than a from-scratch backend.
The explicit constraint governing this phase: **reuse the CMS's existing
architecture wherever possible, never duplicate what it already does.**

---

## 2. What Has Been Completed

### Frontend

**Pages completed** — every screen in the original PRD's wireframe list (Section 9)
has a working route:

| Screen | Route | Notes |
|---|---|---|
| Splash | `/` | Wipe-reveal animation, routes to onboarding or Home based on persisted state |
| Onboarding — Streaming Services | `/onboarding/services` | Doubles as an "edit services" screen from Profile |
| Onboarding — Favorite Movies | `/onboarding/favorites` | Doubles as an "edit taste profile" screen from Profile |
| Home / Quick Filter | `/(tabs)/home` | Time budget + mood selector |
| Recommendation Results | `/results` | Confidence-ranked shortlist |
| Movie Detail | `/movie/[slug]` | Slug-based routing (not numeric id) |
| Group Quick Pick | `/group` | Lobby → voting → results, single-browser simulated multiplayer |
| Post-Watch Feedback | bottom sheet, any tab | Not a route — a dismissible sheet triggered after "Watch on [Service]" |
| Watchlist | `/(tabs)/watchlist` | Swipe-to-remove, "leaving soon" filter |
| Profile | `/(tabs)/profile` | Settings, taste profile, streaming services, logout |

**Components** — 21 MatchCut-specific components (`components/matchcut/*`:
`confidence-badge`, `movie-poster`, `nav-bar`, `poster-tile`, `result-card`,
`score-breakdown`, `service-tag`, `service-tile`, `shortlist-vote-card`,
`side-nav`, `tab-bar`, `watchlist-row`, `post-watch-feedback-sheet`, etc.) plus a
small shadcn/ui-derived primitive set (`avatar`, `button`, `skeleton`, `switch`).

**Responsive layouts** — the app was rebuilt from a fixed 390px mobile-only shell
into a genuine responsive web layout: a persistent left `SideNav` replaces the
bottom `TabBar` at `md:` (≥768px), movie grids go 1 → 2 → 3 columns
(mobile/tablet/desktop), and Movie Detail becomes a real two-column
poster-plus-content layout on desktop instead of a stacked mobile card. Verified
in-browser at 390px, 768px, and 1440px.

**Animations** — Framer Motion throughout: splash wipe-reveal, staggered list
entrances on Results, accordion expand on rationale ("Why this match"), countdown
depletion bar (Group voting), spring pop-ins on selection states.

**Theme** — dark-only, single design-token set in `globals.css` (Tailwind v4
`@theme` CSS-first config), no light-mode toggle by design.

**Routing** — Next.js 15 App Router, route groups (`(tabs)`) for the persistent
nav shell, dynamic segment `[slug]` for movie detail.

**State management** — Zustand stores, split by persistence need:
- Persisted (`localStorage`): `user-store` (onboarding state, subscribed services,
  favorite movie ids), `watchlist-store`, `settings-store`, `feedback-store`.
- Ephemeral (session-only): `recommendation-store` (time/mood context — deliberately
  not persisted), `group-store` (simulated multiplayer session), `toast-store`.

**Data layer** — fully migrated off mock data onto TanStack Query hooks
(`lib/queries/movies.ts`) hitting the real `MatchCut.Api` backend via a typed
fetch client (`lib/api/client.ts`) that unwraps the API's `{success, data,
message}` envelope. An adapter layer (`lib/adapters/movie.ts`) maps backend DTOs
to the app's internal camelCase domain model, so no component ever touches a raw
API shape. Movie/genre/cast ids are backend GUIDs (strings), not TMDb's numeric
ids — this migration is done.

**Current limitations**:
- Watchlist/favorites/onboarding preferences are still **client-only**
  (`localStorage` via Zustand) — not yet persisted server-side per authenticated
  user. This is the single biggest frontend gap going into the backend phase.
- No real authentication UI yet (no Login/Register screens) — the app has no
  concept of a logged-in consumer user today, even though the backend now has
  `/api/auth/*` endpoints ready to be wired up.
- Recommendation ranking (Watch Confidence Score) runs entirely client-side over
  a full fetched movie list — fine at current catalog size (10 seed movies), will
  need to move server-side as the catalog grows (see Gap Analysis).
- No reviews/ratings UI, no watch-status UI (Want to Watch/Watching/Completed/etc.
  — the backend has full support, frontend does not surface it yet).
- No image/poster uploads from the consumer side (expected — that's an admin CMS
  concern) and no real poster images yet (seed movies have `posterImageUrl: null`,
  rendering the gradient/monogram fallback).

### Design

**PRD coverage** — all functional screens/flows from the PRD are represented in
the frontend. The Watch Confidence Score algorithm (taste match 50% / completion
rate 30% / runtime fit 20%) is implemented per the PRD's description, though
"completion rate" is currently a vote-average proxy rather than real per-user
watch-completion telemetry (see Gap Analysis).

**UI coverage** — full component set from the UI/UX spec is implemented: chips,
tags, badges, progress indicators, countdown bars, confirm dialogs, toast
notifications, segmented controls.

**Figma implementation status** — the original Figma frames (fixed 390×844) are
implemented pixel-for-pixel at mobile width; the responsive tablet/desktop
adaptations beyond that are original layout decisions (not covered by the Figma
mockups, which were mobile-only), designed to stay consistent with the existing
token set and component language.

### Architecture

**Existing CMSEngineV2 architecture** (fully explored and documented in an earlier
architecture-review pass):
- .NET 8, 8+ projects: `CMSEngineV2` (web host — Razor MVC, not Web API),
  `LogicLayes` (business services), `DapperCrud` (generic micro-ORM),
  `ModelEntities`, `SQLHelpers` (legacy stored-proc path), `CommonServices`
  (password hashing, config), `EmailHelpers`, `UserAgent`, and now `MatchCut.Api`
  (the new standalone client-facing API project, see below).
- Traditional server-rendered admin dashboard (Bootstrap/jQuery theme), not a SPA.

**Authentication** — cookie-based (`Microsoft.AspNetCore.Authentication.Cookies`),
no ASP.NET Identity, no JWT/OAuth anywhere in the solution. Login flow:
`AccountController` → `BAccountController` → `AccountDataProvider` → stored proc
`usp_AppUser_Login`. Password check via PBKDF2-HMACSHA1
(`CommonServices/Password/PasswordService.cs`), per-user salt + iteration count
stored in the DB. On success, `BaseController.SetClaim(...)` builds a
`ClaimsPrincipal` (`UserID`, `RoleID`, `EmailID`, `IsSystemRole`, `RoleName`,
`CompanyGUID`, etc.) and signs in via `HttpContext.SignInAsync`.

**Authorization** — a hand-rolled Role→URL permission matrix (`RolePermission`:
`RoleId`/`AppControllerUrlId`/`HavePermission`), checked on every request by
`BaseController.OnActionExecutionAsync` via `ICheckPermission.HasPermission`,
cached 24h in `IMemoryCache`. Not ASP.NET Core's policy system — no
`[Authorize(Roles=...)]` usage anywhere.

**Roles** — single-valued per user (`int RoleID` on the user row, no `UserRoles`
join table).

**Permissions** — data-driven (`AppController`/`AppAction`/`RolePermission` rows),
not code-driven; new controllers get wired in via the existing admin permission
UI, not by editing code.

**CRUD patterns** — two coexisting stacks: a legacy stored-procedure path
(`SQLHelpers`, used by older modules) and the current/preferred path, a generic
`CrudService<T>` (`DapperCrud/Data/CrudService.cs`, Dapper.SimpleCRUD-style,
attribute-driven: `[Table]`, `[Key]`, `[IgnoreInsert/Update/All]`, `[AutoFill]`).
All new MatchCut modules use the `CrudService<T>` path exclusively.

**Repository pattern** — realized by `CrudService<T>` itself: a generic,
attribute-driven repository over any `CrudCommonInfo`-derived entity
(`Get/GetList/GetListPaged/Insert/Update/Delete/UpdateAsDeleted`), obtained via a
process-wide static factory (`DbFactoryProvider.GetFactory()`, bootstrapped once
per process in `Program.cs` via `DatabaseFactories.SetFactory(...)`).

**Service layer** — one interface+implementation pair per business area
(`IMovieService`, `IUserMovieDataService`, `ISponsorService`, `IAnalyticsService`
for the new MatchCut modules; `ITravelService`-style precedent for older modules,
now removed), registered in `LogicLayes/Services/ServicesExtensions.cs`
(`AppServicesExtensions()`). Controllers depend on the interface, never the
concrete `CrudService<T>` directly.

**Database architecture** — SQL Server, no EF Core migrations anywhere in the
solution; schema changes ship as idempotent, hand-written SQL scripts
(`IF OBJECT_ID(...) IS NULL BEGIN ... END`), `uniqueidentifier` PKs
(`DEFAULT NEWID()`), a standard audit-column convention on every content table
(`IsActive`, `IsDeleted`, `AddedOn/By`, `UpdatedOn/By`, `DeletedOn/By`, via the
shared `CrudCommonInfo` base class, auto-populated by an explicit
`entity.AutoFill()` call before insert/update).

**Existing reusable modules** (confirmed and, where applicable, already reused by
the Movies build-out):
- `CrudService<T>` + `CrudCommonInfo` — the whole generic CRUD/audit engine.
- `ICheckPermission` / the Role→URL permission model.
- `PasswordService` / `EncDecEngine` — password hashing (PBKDF2-HMACSHA1).
- `AccountDataProvider` / `BAccountController` — login/register/reset credential
  logic, reused (not reimplemented) by the new API project's auth endpoints.
- `IEmailHelper` — SMTP + template tokens (MailKit-based).
- `IDropDowns` — lookup/reference-data population pattern.
- The generic file-upload pipeline (`CMSEngineV2/FileUpload`, disk-based under
  `wwwroot/media/*`) — reused for poster/logo/photo uploads in the Movies/Sponsors/
  Cast admin screens.
- The admin Bootstrap/jQuery theme and `_AdminLayout.cshtml` — reused for every
  new admin screen (Movies, Genres, Sponsors, Review moderation).

**What's new since that architecture review** (built in this phase, all
CMS-pattern-consistent, none of it a rewrite):
- Full **Movies module**: `Movies`, `Genres`, `Languages`, `AgeRatings`,
  `StreamingPlatforms`, `MovieCategories`, `ContentDescriptors`, `CastMembers`,
  `MovieTrailers`, `MovieImages` + 5 many-to-many join tables — admin CRUD screens
  (`MovieController`, `MovieCatalogController`) and public read API
  (`MoviesApiController`, `CatalogApiController`).
- Full **per-user data layer**: `UserWatchlist`, `UserFavorites`,
  `UserWatchStatus` (Want to Watch/Watching/Completed/Dropped/Rewatching +
  progress % + last-watched position + completed date), `MovieReviews` (rating +
  text + moderation), `UserWatchHistory` (append-only, powers "recently viewed")
  — service layer (`IUserMovieDataService`) built, **admin review-moderation UI
  exists** (`MovieReviewController`), but no public API endpoints for
  watchlist/favorites/reviews yet (see Gap Analysis).
- **Sponsors module**: `Sponsors`, `SponsoredMovies` — admin CRUD
  (`SponsorController`) built; the existing generic `BannerContent` table was
  extended (not duplicated) with `CampaignStartDate/EndDate/CTAText/CTAUrl` for
  MatchCut's homepage banner needs.
- **Analytics module**: `AnalyticsEvents` (high-volume append-only log,
  deliberately not using the `CrudCommonInfo` convention — no soft-delete need),
  `IAnalyticsService` — event logging exists (`MovieView` is logged today from the
  API's movie-detail endpoint), no reporting/dashboard surface yet.
- **A new standalone client-facing API project, `MatchCut.Api`** — separated out
  of the admin CMS project entirely so the admin backend and the consumer API are
  independently deployable. Built with real layering: thin `ControllerBase`
  controllers → the existing `LogicLayes` service interfaces (reused, not
  duplicated) → a dedicated `IMovieMapper`/`MovieMapper` mapping layer (extracted
  out of the DTOs, which previously had mapping logic living on them — an SRP
  fix) → a global `ExceptionHandlingMiddleware` for consistent error responses →
  `IAuthService`/`AuthService` wrapping the CMS's existing credential-check logic.
  Runs as its own process (`http://localhost:5200` in dev) with its own cookie
  session (deliberately not sharing a cookie with the admin CMS process — no
  shared ASP.NET Core Data Protection key ring exists in the solution, and adding
  one for no functional benefit was judged not worth the extra infrastructure).
- **The Travel/"Cheerful Holiday" demo module has been fully removed** — it was
  scaffolding copied as a reference pattern to build the Movies module against,
  not real product functionality. Removal included 10 database tables, ~44 admin
  and public Razor views, the public marketing site route, and the admin
  dashboard (which depended on Travel stats and has been rebuilt around real
  Movies/Genres/Reviews/Sponsors counts instead). The site root (`/`) now
  redirects straight to `/account/login`.

---

## 3. What Still Needs To Be Built

### Frontend Remaining
- Login/Register/Forgot-password screens (none exist yet — the app has no
  authenticated-user concept today).
- Wire `/api/auth/*` into the frontend; replace `localStorage`-only user state
  with real session-backed auth.
- Wire watchlist/favorites/watch-status to real per-user API endpoints once those
  exist (currently `localStorage` only).
- Reviews/ratings UI (write a review, see others' reviews) — backend model and
  moderation exist, no frontend screens.
- Watch-status UI (mark Watching/Completed/Dropped/Rewatching, track progress).
- Profile → real account fields (avatar upload, change password) instead of the
  current settings-only Profile screen.
- Recently-viewed / watch-history surface (backend already logs it).
- Banner/sponsor rendering on Home (backend content model exists, nothing renders
  it yet).

### Backend
- Public API endpoints for: watchlist (add/remove/list), favorites, watch status,
  reviews (create/list/moderate-visible), watch history, recommendations
  (currently 100% client-side), banners, sponsors, notifications.
- A real recommendation service (move the confidence-ranking logic — currently in
  `frontend/src/lib/matchcut/confidence.ts` — server-side as the catalog grows
  past what's reasonable to ship to the client in one response).
- TMDb integration (see §"Movie Data" in the backend plan) — today's movie data
  is 100% CMS-entered; TMDb as a primary source with CMS as the fallback/override
  layer is designed but not built.

### Database
- Tables for: Notifications, Reports/aggregated-analytics views, referral-link
  tracking (monetization). Everything else needed for the modules already listed
  above exists.

### CMS
- Notifications admin (compose/send), Reports/analytics dashboard screens, banner
  campaign scheduling UI (the DB columns exist; no admin screen surfaces
  `CampaignStartDate/EndDate` scheduling yet beyond raw field entry).

### API
- Auth: `/api/auth/register|login|logout|me` exist; password-reset flow does not
  yet have an API wrapper (the Razor-based admin reset flow exists and could be
  reused the same way login was).
- Everything under "Public API endpoints" above.

### Authentication
- Frontend login/register UI (see Frontend Remaining).
- Social/OAuth login — not started, not required for Phase 1.
- Email verification flow — the CMS has an `IsVerified` field and email
  infrastructure (`IEmailHelper`) but no verification-link flow wired for
  consumer registration yet.

### Deployment
- No production hosting decided/configured for either backend process or the
  frontend. No reverse-proxy config for the "both apps behind one domain" plan
  from the architecture review. No CI/CD pipeline (a `.github/` folder exists but
  is empty).

### Monitoring
- No logging aggregation, no APM/error tracking (e.g. Sentry-equivalent), no
  uptime monitoring. The CMS has file-based Dapper logging capability
  (`DapperCrud/Logs`) but it's disabled by default and not configured for the new
  modules.

### Analytics
- Event logging infrastructure exists (`AnalyticsEvents` table, `IAnalyticsService`)
  and is used in exactly one place today (`MovieView` on the API's movie-detail
  endpoint). None of the other event types described in the PRD's analytics goals
  are wired up yet (see Phase 2 plan's Analytics section for the full target list).

### Monetization
- Data model exists (`Sponsors`, `SponsoredMovies`, extended `BannerContent`).
  No campaign-tracking (impressions/clicks), no referral-link mechanism, no
  frontend rendering of sponsored content, no admin reporting on
  campaign performance.

### Future Features
- Premium subscriptions (explicitly deferred — architecture should not block it,
  nothing built).
- Push/email notifications, social login, real-time group sessions
  (Group Quick Pick is currently simulated/single-browser), a real recommendation
  engine beyond the current rules-based confidence score, native mobile apps.

---

## 4. Gap Analysis

| Area | PRD says | Frontend has | CMS/Backend has | Gap |
|---|---|---|---|---|
| Movie data | TMDb-shaped, real catalog | Fetches real API data, renders correctly | 10 seed movies, full schema for a real catalog | Need either a real TMDb integration or substantially more CMS-entered content — the *pipeline* is proven, the *catalog size* is not production-ready |
| Watch Confidence Score | Blended taste/completion/runtime score | Fully implemented, computed client-side | `VoteAverage` exists per movie; no per-user completion telemetry | "Completion rate" is a vote-average proxy, not real data — will read as accurate but isn't personalized per user yet |
| Watchlist/Favorites | Persistent, personal | Built, but `localStorage`-only | Full schema + service methods, no public API endpoints | The single largest functional gap — a user's watchlist doesn't survive a device change or even a `localStorage` clear |
| Group Quick Pick | Real-time multi-user session | Fully built, but simulated (single browser, fake participants) | No real-time infra (no SignalR/WebSocket anywhere in the solution) | Needs a genuine real-time layer to become a real feature, not a frontend gap alone |
| Auth | Register/login/reset/profile | No UI at all | `/api/auth/*` built and working (register/login/logout/me) | Backend is ahead of frontend here — this is the fastest win available |
| Reviews/Ratings | User-submitted, moderated | No UI | Full schema + moderation admin UI, no public API | Backend ahead of frontend again, but public API endpoints are still missing on both sides |
| Banners/Sponsors | Homepage monetization slots | No rendering | Data model + admin CRUD exist | Frontend has literally nothing to render yet; no public API to fetch active banners/sponsors |
| Analytics | Track searches/clicks/views/retention (full list in Phase 2 doc) | No client-side event firing beyond what the API logs itself | One event type wired (`MovieView`) | Almost the entire analytics surface described in the PRD is unbuilt |
| Notifications | Push/email alerts | Not started | Not started | Fully greenfield — no schema, no service, no UI, on either side |

**Bottom line**: the frontend/backend *data-fetching pipeline* (real API → real DB,
no mock data anywhere) is proven end-to-end for the read-only movie-browsing path.
Everything that requires **knowing who the user is** (watchlist, favorites,
reviews, watch status, personalized recommendations) is built on the backend but
has no public API surface and no frontend UI yet — that is the correct and
obvious next slice of work, which the backend implementation plan
(`MATCHCUT_BACKEND_IMPLEMENTATION_PLAN.md`) is scoped around.
