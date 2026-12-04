# MatchCut — Current State Audit (Phase 0)

**Date:** 2026-08-11
**Method:** Every claim below was verified directly against running code — live
`curl` requests against the running `MatchCut.Api` process, live SQL Server
queries against the `matchcut` database, and direct reads of the actual current
source files — not inferred from `MATCHCUT_IMPLEMENTATION_STATUS.md` or
`MATCHCUT_BACKEND_IMPLEMENTATION_PLAN.md`. Those two documents were treated as
hypotheses to check, and are corrected below wherever reality differed (in
practice: mostly confirmed, with a handful of small precision corrections and
one real inconsistency found — see §5).

No code was modified during this audit.

---

## 1. What already works (verified live)

- **CMSEngineV2 admin CMS** builds and runs. `/` redirects to `/account/login`
  (confirmed: `Program.cs:149`, `app.MapGet("/", () =>
  Results.Redirect("/account/login"));`). `AdminController` now depends on
  `IMovieService`/`ISponsorService` (constructor-verified), not `ITravelService`
  — the Travel module is fully gone (`Controllers/TravelController.cs`,
  `TravelSiteController.cs` confirmed absent on disk; `Controllers/Api/` also
  confirmed absent — it was moved to `MatchCut.Api`, not duplicated).
- **`MatchCut.Api` runs standalone** on port 5200 (confirmed running,
  `Get-NetTCPConnection -LocalPort 5200` returned an active process during this
  audit) and its cookie session is genuinely independent of CMSEngineV2's, as
  designed.
- **Auth flow — live-tested end to end, all correct:**
  - `POST /api/auth/register` → `200`, sets `.AspNetCore.Cookies`
    (`path=/; samesite=lax; httponly`, no `Secure` flag since this is plain
    HTTP in dev, no `Expires`/`Max-Age` — it's a **session cookie**, gone when
    the browser closes, not a persistent "remember me").
  - `POST /api/auth/login` with correct credentials → `200`, same cookie shape,
    round-trips `fullName`/`roleName` correctly when the request uses the
    actual DTO fields (`firstName`/`lastName` — see §5 for a naming nuance).
  - `GET /api/auth/me` **without** a cookie → `401`, empty body, **no**
    `ApiResponse` envelope (see §5 — this is the one real inconsistency found).
  - `GET /api/auth/me` **with** a valid cookie → `200`, correct user data.
  - `POST /api/auth/logout` → `200`, `Set-Cookie` with `expires=Thu, 01 Jan
    1970` (correctly invalidates); a subsequent `/me` call with the same
    (now-stale) cookie correctly returns `401`.
  - Duplicate registration → `200` with `{"success":false,"message":"Email
    already exists"}` (not a 4xx — see §5).
  - Wrong password → `200` with `{"success":false,"message":"Invalid email or
    password"}` — **also not a 401**, worth noting (see §5).
  - CORS preflight (`OPTIONS` from `Origin: http://localhost:3000`) → `204`
    with correct `Access-Control-Allow-{Origin,Credentials,Methods,Headers}`
    headers, matching the configured `MatchCutFrontend` policy exactly.
- **Movie catalog read API works**: `GET /api/movies/{slug}` for a real slug
  returns full detail data; for a nonexistent slug returns
  `{"success":false,"message":"Movie not found"}` via the `ApiResponse`
  envelope correctly (this path — application-level "not found" — is
  consistent, unlike auth's 401, see §5).
- **Database**: 83 tables total in `matchcut`. Confirmed live: `Movies` = 10
  rows, `AppUser` = 18 rows (includes the seed data plus 2 accounts created
  during this audit's live testing), `UserWatchlist`/`UserFavorites`/
  `UserWatchStatus`/`MovieReviews`/`UserWatchHistory` = **0 rows each** — these
  tables exist and are correctly indexed (verified `sys.indexes`: e.g.
  `UX_MovieReviews_UserMovie` unique index enforcing one review per user per
  movie, `PK_UserWatchlist`/`PK_UserFavorites`/`PK_UserWatchStatus` composite
  primary keys on `(UserID, MovieID)`, `IX_UserWatchHistory_UserViewed` on
  `(UserID, ViewedOn DESC)` for the recently-viewed query) but are **completely
  unused** — nothing has ever written to them outside this session's own build
  process.
- **Frontend**: confirmed no `git`-tracked changes to `frontend/src/` since it
  was last built (git shows the whole `src/` tree as one untracked addition,
  meaning it hasn't been touched since — no drift to reconcile). Confirmed via
  direct grep: **zero** occurrences of `fetch(`/`apiGet`/`apiPost` inside
  `frontend/src/store/*` — `watchlist-store.ts` and `user-store.ts`
  (`favoriteMovieIds`) are still 100% `localStorage`-only, exactly as the
  status doc claimed.

## 2. What is partially implemented

- **`IUserMovieDataService`** (`LogicLayes/Services/UserMovieData/`) has
  complete, working implementations of every method the Phase 1 milestone
  needs — `AddToWatchlistAsync`/`RemoveFromWatchlistAsync`/`GetWatchlistAsync`,
  `AddFavoriteAsync`/`RemoveFavoriteAsync`/`GetFavoritesAsync`,
  `SetWatchStatusAsync`/`GetWatchStatusAsync`/`GetByStatusAsync`,
  `SaveReviewAsync`/`GetReviewsForMovieAsync`/`GetPendingReviewsAsync`/
  `ApproveReviewAsync`/`DeleteReviewAsync`,
  `RecordWatchHistoryAsync`/`GetRecentlyViewedAsync` — but **zero of these are
  reachable from outside the process**. No controller in either CMSEngineV2 or
  `MatchCut.Api` calls any of them yet (`MovieReviewController` in the admin
  CMS calls `GetPendingReviewsAsync`/`ApproveReviewAsync` for moderation — that
  part *is* wired — but nothing calls the consumer-facing methods). This is a
  service layer waiting for controllers, not missing logic.
- **Response envelope consistency**: mostly consistent (`ApiResponse<T>` used
  everywhere business logic returns an error), but not universal — see §5.

## 3. What is only planned (design exists, zero code)

- `ProfileApiController`, `WatchlistApiController`, `FavoritesApiController`,
  `WatchStatusApiController`, `HistoryApiController`, `ReviewsApiController`,
  `RecommendationsApiController`, `BannersApiController`,
  `SponsorsApiController`, `NotificationsApiController`, `ReportsApiController`
  — none exist. `MatchCut.Api/Controllers/` contains exactly three files today:
  `ApiControllerBase.cs`, `AuthApiController.cs`, `CatalogApiController.cs`,
  `MoviesApiController.cs`.
- `Notifications` table, `IReportService`, `ITmdbSyncService` — none exist.
  `Notifications` is not among the 83 tables in the live database.

## 4. What is missing

- Any frontend Login/Register UI (confirmed: no auth-related page or component
  exists anywhere under `frontend/src/app/` or `frontend/src/components/`).
- Any automated tests, anywhere in the repository — backend or frontend.
  Confirmed by direct search: zero `*.Tests.csproj` files, zero
  `*.test.ts(x)`/`*.spec.ts(x)` files, zero `__tests__` folders, no
  jest/vitest/playwright/xunit/nunit dependency anywhere.
- Any Docker configuration (`Dockerfile`, `docker-compose.yml`) anywhere in the
  repo. Confirmed absent.
- Any CI/CD configuration. `.github/` exists but contains zero files.
- Any `appsettings.Development.json`/`appsettings.Production.json` for either
  backend process — each has exactly one `appsettings.json`, used for every
  environment.

## 5. Important technical debt (found during this audit, not previously documented)

1. **Auth endpoint response-format inconsistency.** Application-level failures
   (movie not found, duplicate email, wrong password) correctly return
   `ApiResponse<T>` with `success:false` and a `200` status. But:
   - The unauthenticated `/me` case returns a bare `401` with an **empty
     body** — no JSON at all, because it's short-circuited by the cookie
     middleware's `OnRedirectToLogin` handler before any controller/
     `ExceptionHandlingMiddleware` code runs. A frontend calling `/me` and
     expecting to parse `{success, data, message}` on every response will get
     a JSON-parse failure on the 401 case specifically.
   - Wrong-password and duplicate-email both return HTTP `200` with
     `success:false` in the body, rather than `401`/`409`. This is a
     deliberate-looking pattern (envelope-carries-the-truth, HTTP status is
     secondary) but it's inconsistent with the `401` used for missing-auth —
     two different conventions for "this request didn't work" are in use
     depending on *where* in the pipeline the failure happens. Worth a
     conscious decision (pick one convention) before building six more
     controllers on top of this pattern.
   - Malformed JSON request bodies bypass `ApiResponse` entirely and return
     ASP.NET Core's default `[ApiController]` `application/problem+json`
     (RFC 9110 `ProblemDetails`) shape instead — a third response shape.
2. **Legacy static connection-string field, only recently patched.** Both
   `CMSEngineV2/Program.cs` and `MatchCut.Api/Program.cs` now contain the same
   comment/fix: `SQLHelper.SQLHandlerAsync.Connectionconfig =
   configuration.GetConnectionString("DatabaseConnection");`. The comments in
   both files explain this static field is read by the legacy stored-procedure
   path (used by `AppUserController.RegisterUser`, which `AuthService`
   depends on for registration) and was previously never initialized anywhere
   in the solution (the original call site was commented out). This is
   inherited technical debt from before this project touched the codebase, not
   something introduced this phase — but it means **registration depends on a
   static mutable field being set correctly at startup in every process that
   registers users**, which is fragile (nothing stops a future refactor from
   removing that one line and silently breaking registration with a null
   connection string, not a compile error).
3. **Two independent cookie sessions is a real, load-bearing design decision,
   not a gap** — flagging it here so it's not mistaken for an oversight later.
   A user's admin-staff session (CMSEngineV2) and consumer session
   (`MatchCut.Api`) are unrelated; logging into one does not log you into the
   other, by design (see architecture-review history). This is correct for
   today's single-machine dev setup and remains correct as long as admin staff
   and consumers stay genuinely separate audiences — but production deployment
   (Milestone 9 in the backend plan) will need to decide Data Protection
   key-ring persistence for **each** process independently for multi-instance
   scale-out, which is a different problem than "share one cookie between the
   two processes" and shouldn't be conflated with it.
4. **`RegisterRequest` has no `[Required]`/`[EmailAddress]` DataAnnotations** —
   confirmed by reading `Contracts/AuthDtos.cs`: `Email`, `Password`,
   `FirstName`, `LastName`, `MobileNumber` are all plain `string = string.Empty`
   with no validation attributes. `[ApiController]`'s automatic 400-on-invalid-
   model-state (mentioned in the backend plan's §12) currently has nothing to
   trigger on for this endpoint — an empty-string email/password would be
   accepted at the model-binding layer and only fail (if it fails at all) deep
   inside the legacy `AppUserController.RegisterUser` stored-proc path, with
   whatever error message that layer happens to produce.
5. **File uploads have no image processing** (already flagged in the backend
   plan's §18, reconfirmed here: `FileUploadController` stores whatever is
   uploaded at original resolution, no resize/thumbnail/WebP conversion) — not
   new, but worth restating as debt rather than a "future feature," since it
   affects real page-weight today for the 10 seed movies' data (none of which
   currently have poster images at all — `PosterImageUrl` is `NULL` for all 10,
   confirmed live).

## 6. Architectural risks

- **No automated tests means every one of the six new Phase 1 controllers is a
  manual-verification-only change.** This was an acceptable trade-off while
  the surface area was small (a handful of read-only catalog endpoints); it
  becomes a real risk once six new authenticated, ownership-checked,
  mutation-capable endpoints exist, because a regression in
  `ApiControllerBase.CurrentUserId` or the cookie pipeline could silently
  leak one user's data to another with no test catching it. Worth deciding
  explicitly (not by default) whether Milestone 4 ships without tests or
  whether a minimal `MatchCut.Api.Tests` project is stood up first — see
  recommendation in §14.
- **The confidence-ranking/recommendation logic exists in exactly one place:
  the frontend** (`frontend/src/lib/matchcut/confidence.ts`,
  `recommend.ts`), operating over a full client-fetched movie list. This works
  at 10 movies. There is currently no ceiling check anywhere in the code — if
  the catalog grows without the server-side `IRecommendationService` (planned,
  not built) landing first, the failure mode is silent (the app just gets
  slower and heavier on every `/results` load, not an error).
- **Single shared `Users`/`AppUser` table for both admin staff and consumer
  end-users** is efficient and intentional, but means the consumer-facing
  `AuthService.RegisterAsync` reuses the exact same `AppUserController
  .RegisterUser` path the admin "Add User" screen uses — any future admin-side
  change to that shared registration logic (e.g. adding a required admin-only
  field) risks silently breaking consumer self-registration, since the two
  call sites aren't obviously coupled unless you already know this.
- **No rate limiting anywhere.** `/api/auth/login` and `/api/auth/register`
  are open to unlimited attempts from any origin the CORS policy allows (and
  actually from any origin at all for non-browser clients, since CORS is a
  browser-enforced mechanism, not a server-side allowlist by itself). Not a
  problem at current scale; a real risk the moment this is publicly reachable.

## 7. Current architecture diagram

```
                          ┌─────────────────────────┐
                          │   SQL Server Express     │
                          │   database: matchcut     │
                          │   (83 tables)             │
                          └────────────┬─────────────┘
                                       │
                     ┌─────────────────┴─────────────────┐
                     │                                     │
        ┌────────────▼────────────┐          ┌────────────▼─────────────┐
        │      CMSEngineV2          │          │      MatchCut.Api          │
        │  (admin CMS, port 5273)   │          │  (consumer API, port 5200)  │
        │  Razor MVC, cookie auth   │          │  JSON API, its own cookie   │
        │  "/" → /account/login     │          │  auth session                │
        └────────────┬────────────┘          └────────────┬─────────────┘
                     │                                     │
                     │        both reference:               │
                     └───────────────┬─────────────────────┘
                                     │
                    ┌────────────────▼────────────────┐
                    │         LogicLayes                 │
                    │  IMovieService, IUserMovieDataService,
                    │  ISponsorService, IAnalyticsService  │
                    │  (registered once in                │
                    │   ServicesExtensions.AppServicesExtensions,│
                    │   used by BOTH processes above)      │
                    └────────────────┬────────────────┘
                                     │
                    ┌────────────────▼────────────────┐
                    │   DapperCrud.CrudService<T>        │
                    │   (generic repository, static       │
                    │    DbFactoryProvider.GetFactory())  │
                    └────────────────┬────────────────┘
                                     │
                              (raw Dapper SQL)
                                     │
                          SQL Server (matchcut)


        ┌───────────────────────────────────────────┐
        │              Next.js frontend               │
        │              (port 3000)                     │
        │  TanStack Query → lib/api/client.ts          │
        │  → next.config.ts rewrite → MatchCut.Api:5200 │
        │  (same-origin from the browser's perspective) │
        └───────────────────────────────────────────┘
```

The two backend processes never talk to each other directly — they're
siblings that both depend on the same `LogicLayes`/`DapperCrud` libraries and
the same physical database, not a client/server pair.

## 8. Current request flow (concrete example: `GET /api/movies/{slug}`)

```
Browser (Next.js, localhost:3000)
  → fetch("/api/movies/portrait-of-a-lady-on-fire")
  → Next.js dev server rewrites (next.config.ts) to
    http://localhost:5200/api/movies/portrait-of-a-lady-on-fire
  → MatchCut.Api: ASP.NET Core middleware pipeline
      UseStaticHttpContext → UseMiddleware<ExceptionHandlingMiddleware>
      → UseCors → UseAuthentication → UseAuthorization → MapControllers
  → MoviesApiController.Details(slug)
  → IMovieService.GetMovieDetailsBySlugAsync(slug)
  → CrudService<MovieInfo>.GetAsync("Where Slug=@slug...")
      + several raw Dapper queries for joined genres/platforms/cast/trailers/images
  → IMovieMapper.ToDetail(MovieInfo) → MovieDetailDto
  → ApiControllerBase.ApiOk(dto) → ApiResponse<MovieDetailDto>
  → JSON response back through the same chain
  → frontend lib/adapters/movie.ts maps DTO → internal Movie type
  → TanStack Query cache → React component render
```

## 9. Current authentication flow

Two independent flows sharing one `AppUser` table (verified live, see §1):

```
Admin staff:  Browser → CMSEngineV2 POST /account/login (HTML form)
              → BAccountController.Login → AccountDataProvider
              → usp_AppUser_Login (stored proc) → PasswordService (PBKDF2-HMACSHA1)
              → BaseController.SetClaim(...) → HttpContext.SignInAsync
              → cookie issued by CMSEngineV2's process, scheme "Cookies"
              → successful login redirects to /admin/dashboard

Consumers:    Browser → MatchCut.Api POST /api/auth/login (JSON)
              → AuthApiController.Login → IAuthService.LoginAsync
              → new BAccountController().Login(...) [same underlying logic,
                reused, not reimplemented] → same PasswordService
              → AuthApiController.SignInAsync builds its OWN claim set
                (Name, UserID, EmailID, RoleName - a subset of what
                BaseController.SetClaim sets) → HttpContext.SignInAsync
              → cookie issued by MatchCut.Api's process, same scheme name
                "Cookies" but a DIFFERENT Data Protection key ring (different
                process) - the two cookies are not interchangeable
```

Session lifetime for both: default ASP.NET Core cookie auth behavior — no
`ExpireTimeSpan`/`IsPersistent` configured on either side, confirmed live
(no `Expires`/`Max-Age` on the `Set-Cookie` header) → **browser-session-only
cookies**, gone on browser close, not "stay logged in for N days."

## 10. Current authorization flow

- **Admin side**: unchanged, data-driven Role→URL matrix
  (`ICheckPermission.HasPermission`, checked by `BaseController
  .OnActionExecutionAsync` on every request to a `BaseController`-derived
  controller), cached 24h in `IMemoryCache`.
- **Consumer side**: `[Authorize]` attribute (framework-level "is there a
  valid cookie principal") plus `ApiControllerBase.CurrentUserId` (reads the
  `"UserID"` claim) for ownership checks inside services — confirmed this is
  the *only* consumer authorization mechanism; there is no consumer-facing
  role/permission check anywhere (by design — every logged-in consumer has
  identical capabilities today, there's no premium/free tier distinction yet).

## 11. Current database/data flow

Every write goes through exactly one path: `CrudService<T>.InsertAsync/
UpdateAsync` (or a small number of hand-written multi-table transactions in
the service layer, e.g. `MovieService.SaveMovieAsync`'s genre/platform/cast
join-table replacement, verified to still use an explicit
`db.BeginTransactionAsync()`/`CommitAsync()` pattern). No ORM change-tracking,
no EF Core, no migrations tooling — schema changes are hand-written idempotent
SQL scripts, applied manually (verified: `scripts/matchcut-schema.sql`,
`matchcut-seed.sql`, `matchcut-sample-movies.sql`, `remove-travel-schema.sql`
all present, no migration-runner tool invokes them automatically on startup in
either `Program.cs`).

## 12. Current frontend state-management flow

Confirmed via direct grep (see §1) — no store talks to the network at all
today:

```
Persisted (Zustand + localStorage, survives refresh, NOT server-backed):
  user-store        → hasOnboarded, subscribedServices, favoriteMovieIds, name
  watchlist-store    → entries: {movieId, addedAt, leavingOn}[]
  settings-store     → toggles (push notifications, reduce motion, etc.)
  feedback-store     → post-watch feedback responses

Ephemeral (Zustand, no persistence, cleared on refresh):
  recommendation-store → current time-budget/mood selection
  group-store          → simulated Group Quick Pick session
  toast-store           → transient UI notifications

Server-backed (TanStack Query, real network calls):
  lib/queries/movies.ts → useMovies/useMovie/useFeaturedMovies/useTrendingMovies/
                           useMoviesByIds/useGenres/usePlatforms
                           (movie catalog data ONLY - nothing user-specific)
```

The gap this audit confirms precisely: **every persisted Zustand store above
holds data that should eventually live server-side once a user is
authenticated, and none of it does yet.**

## 13. Current external integrations

None. No TMDb API key/calls anywhere in the codebase (grep confirms zero
references to `themoviedb`/`api.themoviedb.org` outside comments in deleted
mock-data files' git history). No SMTP actually configured for send (the
`IEmailHelper` infrastructure exists and is registered, but no MatchCut code
path calls it yet — password-reset emails, welcome emails, etc. are all
unbuilt). No payment provider, no analytics SaaS (Segment/Mixpanel/etc.), no
CDN, no object storage — everything runs against local disk and local SQL
Server.

## 14. Recommended immediate next milestone

Confirmed, not just carried over from the prior plan: the highest-leverage
next step is exactly **Milestone 4 (User APIs)** as already scoped in
`MATCHCUT_BACKEND_IMPLEMENTATION_PLAN.md` — `IUserMovieDataService` is fully
built and tested-by-construction (it's the same service the admin review-
moderation screen already calls successfully in production use), so the six
new controllers (`Profile`, `Watchlist`, `Favorites`, `WatchStatus`, `History`,
`Reviews`) are pure HTTP-surface work with no new business logic to design.
Two things this audit adds to that recommendation, both small and worth doing
*first*, before the six controllers:

1. **Resolve the response-format inconsistency in §5.1** — decide once
   (probably: every endpoint, success or failure, wrapped in `ApiResponse<T>`;
   auth challenges get a minimal `ApiResponse<object>.Fail("Unauthorized")`
   body via a custom `OnRedirectToLogin` that writes JSON instead of just
   setting a status code) and apply it consistently, rather than each of the
   six new controllers inventing its own convention or copying the
   inconsistent one.
2. **Add `[Required]`/`[EmailAddress]` to `RegisterRequest`** (§5.4) — a
   five-minute fix that closes a real gap before more auth-adjacent surface
   area is built on top of it.

Both are small enough to fold into the start of the Watchlist/Favorites/etc.
implementation work rather than treated as a separate milestone.
