# MatchCut — Backend Implementation Plan

**Companion document to:** `MATCHCUT_IMPLEMENTATION_STATUS.md`
**Governing principle:** Do not rewrite CMSEngineV2. Reuse existing architecture,
patterns, and infrastructure wherever it fits. Only extend where MatchCut needs
something the CMS genuinely does not have. This document is architecture and
design only — no code is written here.

---

# Part 1 — Cross-Cutting Architecture

## 1. Existing reusable modules (what MatchCut stands on)

| Module | Location | Reused for |
|---|---|---|
| `CrudService<T>` + `CrudCommonInfo` | `DapperCrud/Data/`, `ModelEntities/CommonEntities/` | Every MatchCut entity's persistence — this **is** the repository layer (see §10) |
| `ICheckPermission` / Role→URL matrix | `CMSEngineV2/Repos/CheckPermission.cs` | Admin-side authorization for every new admin controller |
| `PasswordService` / `EncDecEngine` | `CommonServices/Password/`, `CommonServices/DataHandling/` | Consumer registration/login password hashing — same algorithm, same tables, no new hashing logic |
| `AccountDataProvider` / `BAccountController` | `LogicLayes/DataProvider/`, `LogicLayes/BusinessController/` | Credential validation reused by `MatchCut.Api`'s `AuthService` |
| `IEmailHelper` | `EmailHelpers/Helper/` | Password-reset emails, future notification emails |
| `IDropDowns` | `CMSEngineV2/Dropdown/` | Lookup population pattern for admin forms |
| Generic file upload | `CMSEngineV2/FileUpload/FileUploadController.cs` | Poster/backdrop/logo/photo uploads across Movies/Sponsors/CastMembers |
| Admin theme / `_AdminLayout.cshtml` | `CMSEngineV2/Views/Shared/` | Every new admin screen |
| `AppUser` table + login/session model | existing `Users` schema | The single identity table for **both** admin staff and consumer end-users (differentiated by `RoleID`, not a separate table) |

## 2. New MatchCut modules

Already built (see status doc for detail): **Movies, Genres, Languages,
AgeRatings, StreamingPlatforms, MovieCategories, ContentDescriptors, CastMembers,
Sponsors, Analytics (partial)**, plus the per-user data schema for **Watchlist,
Favorites, Watch Status, Reviews, Watch History** (schema + service layer done,
public API not yet exposed).

Net-new for this phase, designed in Part 2 below: **Authentication (public API,
already built)**, **User Profile (public API)**, **Recommendations (server-side)**,
**Banners (public API)**, **Notifications (greenfield)**, **Reports (greenfield,
read-layer over existing Analytics data)**.

## 3. Database changes

Everything under Movies/Sponsors/Analytics/per-user-data already exists (see
`scripts/matchcut-schema.sql`). This phase adds exactly two new tables
(`Notifications`, optionally `ReportSnapshots` for cached rollups — see §Reports)
and zero schema changes to anything else. Full detail in Part 2 per module.

## 4. API design

- **Host**: `MatchCut.Api`, the standalone project — not CMSEngineV2. All consumer
  and public-catalog endpoints live here; the admin CMS never serves JSON.
- **Convention**: `[Route("api/[resource-plural]")]`, e.g. `api/movies`,
  `api/watchlist`, `api/reviews`. Resource-oriented, not RPC-style.
- **Response envelope**: every endpoint returns `ApiResponse<T>`
  (`{ success, data, message }`) or `ApiPagedResponse<T>`
  (adds `total, page, pageSize`) — already established, reused for every new
  endpoint (see §15).
- **Versioning**: not introduced yet — single unversioned `api/` surface is
  appropriate at current scale. Revisit only if a breaking change to a
  already-shipped mobile client becomes necessary.
- **Anonymous vs authenticated**: catalog browsing (movies, genres, platforms,
  banners) stays anonymous-friendly (already true today — good for SEO and
  low-friction browsing). Anything user-specific (watchlist, favorites, watch
  status, reviews-write, profile) requires the consumer cookie session.

## 5. Authentication flow

Two independent authentication surfaces, sharing one `AppUser` table:

```
Admin staff:  Browser → CMSEngineV2 /account/login (Razor form)
              → BAccountController → AccountDataProvider → usp_AppUser_Login
              → BaseController.SetClaim → cookie issued by CMSEngineV2's own process

Consumers:    Browser → MatchCut.Api POST /api/auth/login (JSON)
              → AuthService (wraps the SAME AccountDataProvider/PasswordService)
              → same claim set → cookie issued by MatchCut.Api's own process
```

Both processes read/write the same `Users` table and use the same password
hashing — a person's credentials work in either flow, but the *session* (cookie)
is per-process. This was a deliberate decision (see architecture-review history):
no shared Data Protection key ring exists in the solution, and introducing one
purely to let two processes read each other's cookies has no functional benefit
here, since admin staff and consumer end-users are different audiences hitting
different entry points. **Status: built.** `POST /api/auth/register`,
`POST /api/auth/login`, `POST /api/auth/logout`, `GET /api/auth/me` all exist and
work today.

## 6. Authorization

- **Admin side**: unchanged — the existing Role→URL `RolePermission` matrix, data-
  driven, wired through the existing admin permission-management screen for every
  new controller (Movies, Sponsors, Reviews already wired this way).
- **Consumer side**: deliberately **not** routed through the admin permission
  matrix (that system answers "can this staff role hit this admin URL," which
  doesn't map to "does this watchlist item belong to this user"). Consumer
  endpoints use `[Authorize]` (authenticated-or-not gate) plus explicit
  ownership checks inside the service layer (`WHERE UserID = currentUserId`,
  already the pattern in `UserMovieDataService`). This is unchanged from the
  original architecture decision and stays correct for every new consumer
  endpoint in Part 2.

## 7. Entity relationships

```
AppUser (existing) 1───* UserWatchlist, UserFavorites, UserWatchStatus,
                          MovieReviews, UserWatchHistory, Notifications

Movies  *───* Genres              (via MovieGenres)
        *───* MovieCategories     (via MovieCategoryMap)
        *───* StreamingPlatforms  (via MoviePlatforms, +DeepLinkUrl)
        *───* ContentDescriptors  (via MovieContentDescriptors)
        *───* CastMembers         (via MovieCast, +CharacterName, +DisplayOrder)
        1───* MovieTrailers, MovieImages
        *───1 AgeRatings, *───1 Languages (both nullable FKs)

Sponsors *───* Movies (via SponsoredMovies, +StartDate/EndDate)

AnalyticsEvents  *───1 AppUser (nullable — anonymous events allowed)
                 *───1 Movies  (nullable — not every event is movie-scoped)

BannerContent (existing, generic) — extended with CampaignStartDate/EndDate/
                                     CTAText/CTAUrl, used for homepage banners
```

## 8. Folder structure

**`MatchCut.Api/`** (established, see status doc for what already exists):
```
Controllers/    thin, one per resource (MoviesApiController, CatalogApiController,
                AuthApiController, + new: ProfileApiController, WatchlistApiController,
                FavoritesApiController, WatchStatusApiController, ReviewsApiController,
                RecommendationsApiController, BannersApiController, SponsorsApiController,
                NotificationsApiController, ReportsApiController)
Contracts/      request/response DTOs, no logic on them (ApiResponse.cs, MovieDtos.cs,
                AuthDtos.cs, + new: ProfileDtos.cs, WatchlistDtos.cs, ReviewDtos.cs, ...)
Mapping/        I*Mapper / *Mapper per resource (extends the existing IMovieMapper pattern)
Services/       IAuthService/AuthService pattern — new: IProfileService, INotificationService,
                IRecommendationService, IReportService (thin wrappers/new logic; everything
                that's really a LogicLayes concern stays in LogicLayes, see §9)
Middleware/     ExceptionHandlingMiddleware (existing, reused for every new endpoint)
Extensions/     ServiceCollectionExtensions.AddMatchCutApi(...) — every new service
                registered here, same as today
```

**`CMSEngineV2/` additions**: `Controllers/NotificationController.cs` (admin
compose/send screen, if built — see Part 2), no other new admin controllers
required this phase (Movies/Genres/Sponsors/Reviews admin already exist).

**`LogicLayes/Services/` additions**: `Notifications/`, `Reports/` — following the
exact folder-per-module convention already used by `Movies/`, `Sponsors/`,
`UserMovieData/`, `Analytics/`.

## 9. Service layer

Unchanged pattern: one interface + one `sealed class` implementation per business
area, registered in `ServicesExtensions.AppServicesExtensions()`, consumed by
both admin controllers (CMSEngineV2) and API controllers (MatchCut.Api) — this is
the actual reuse boundary; a service like `IMovieService` already serves both an
admin Razor controller and a JSON API controller without duplication. New
services this phase: `INotificationService` (LogicLayes — CRUD + "get unread for
user"), `IReportService` (LogicLayes — read-only aggregation queries),
`IRecommendationService` (LogicLayes — the confidence-ranking logic currently
living in the frontend, moved server-side, see Part 2 → Recommendations).

## 10. Repository layer

There is no separate "Repository" class per entity in this codebase, and MatchCut
should not introduce one — `CrudService<T>` **is** the repository layer (generic,
attribute-driven, one per entity type, instantiated as a property on the owning
service, e.g. `IMovieService.Movies : CrudService<MovieInfo>`). Introducing a
second, MatchCut-specific repository abstraction on top of `CrudService<T>` would
be pure ceremony — it already satisfies the Repository pattern's actual purpose
(hide persistence details behind a narrow contract) and is already
dependency-inverted from the controller's perspective (controllers depend on
`IMovieService`, never on `CrudService<T>` or SQL directly).

## 11. DTOs

Pattern established by `MatchCut.Api/Contracts/`: DTOs are plain data holders,
**no mapping logic on them** (a past mistake already fixed — see status doc).
Mapping lives in `Mapping/*Mapper.cs`, one mapper per resource, injected via
interface. Every new module in Part 2 follows this: `{Resource}Dto` /
`{Resource}SummaryDto` in `Contracts/`, `I{Resource}Mapper`/`{Resource}Mapper` in
`Mapping/`.

## 12. Validation

- `[ApiController]` on every controller already gives automatic 400 responses for
  model-binding/DataAnnotation failures (`[Required]`, `[Range]`, `[EmailAddress]`,
  etc. — already used on entities like `MovieReviewInfo.Rating` with
  `[Range(1,10)]`).
- Custom validation (e.g. "watch status must be one of the 5 known values",
  "review rating 1–10", "email not already registered") lives in the relevant
  `Service` method, returning a typed failure the controller maps to
  `ApiResponse<T>.Fail(...)` with a 400 — not FluentValidation or a new validation
  framework; the codebase has no such dependency today and doesn't need one at
  this scale.

## 13. Logging

The CMS has file-based Dapper query logging (`DapperCrud/Logs`, disabled by
default) — leave as-is, it's a low-level SQL debug tool, not application logging.
For `MatchCut.Api`, use ASP.NET Core's built-in `ILogger<T>` (already available,
zero new dependencies) inside `ExceptionHandlingMiddleware` (log every unhandled
exception with the request path) and in `AuthService` (log failed login attempts
for basic abuse visibility). Do **not** introduce Serilog/NLog/a new logging
framework — out of proportion to what this phase needs, and inconsistent with
"don't add dependencies the codebase doesn't already have a reason for."

## 14. Error handling

`ExceptionHandlingMiddleware` (built, `MatchCut.Api/Middleware/`) is the single
place unhandled exceptions get caught and turned into a consistent
`ApiResponse<object>.Fail(message, statusCode)` JSON response. Every new
controller in Part 2 relies on this instead of local try/catch — controllers stay
thin, matching §"SOLID scope" from the architecture-review history.

## 15. Response format

`ApiResponse<T>` / `ApiPagedResponse<T>` (built, `MatchCut.Api/Contracts/ApiResponse.cs`)
— every endpoint in Part 2 returns one of these two shapes, no exceptions. No new
response type needed for any of the new modules.

## 16. Pagination

Reuses `ModelEntities.CommonEntities.NewFilterInfo` (`Row`/`Fetch`, already the
CMS-wide paging convention) → `CrudService<T>.GetListPagedAsync(pageNumber,
rowsPerPage, condition, orderBy, parameters)` (SQL Server `OFFSET/FETCH` +
`COUNT(1) OVER()`, already how `MoviesApiController`'s list endpoint pages
today) → surfaced to the client via `ApiPagedResponse<T>`. Every new list
endpoint in Part 2 (reviews list, notifications list, watch-history list) follows
this exact pattern — nothing new to design.

## 17. File uploads

Reuses `FileUploadController.SingleUploadimage(folder, prefix, file)` (already
how Movie posters, Sponsor logos, and CastMember photos are uploaded today via
the shared `AdminUploadHelper`). No new upload mechanism needed — Notifications
and Reports have no file-upload surface, and Profile-avatar upload (Part 2)
reuses the identical helper with a new `\media\avatars` folder argument.

## 18. Image handling

**Gap, not a pattern to reuse**: `FileUploadController` validates file type/size
but does **not** resize or generate thumbnails — it stores whatever was uploaded
at original resolution under `wwwroot/media/*`. This was true before MatchCut and
remains true. For Phase 1 this is acceptable (posters are typically pre-sized
before upload), but is flagged as a real gap: no responsive image variants, no
WebP conversion, no CDN. Recommendation: **not** in scope for this phase (would
mean adding an image-processing library, e.g. `SixLabors.ImageSharp`, which
doesn't exist in the solution today) — revisit if poster load performance becomes
a measured problem.

---

# Part 2 — Module Designs

Each module below states its **status** honestly (built / partially built /
greenfield) rather than presenting everything as new work. "Repository" is
omitted from each table since §10 established it's always `CrudService<T>` —
listing it per module would just repeat the same line eighteen times.

## Authentication — ✅ Built

| | |
|---|---|
| DB Tables | existing `AppUser` (no changes) |
| Entities | existing `AfterUserLogin`, `RegisterationInfo`, `LoginInfo` (`ModelEntities/Users/`) |
| DTOs | `MatchCut.Api/Contracts/AuthDtos.cs` — `RegisterRequest`, `LoginRequest`, `AuthUserDto` |
| Service | `MatchCut.Api/Services/IAuthService` — wraps `BAccountController`/`AccountDataProvider`/`PasswordService`, issues the API project's own cookie |
| Controller | `AuthApiController` (`api/auth`) |
| Endpoints | `POST /register`, `POST /login`, `POST /logout`, `GET /me` |
| Validation | Email format, password min-length, "email already registered" check on register |
| Permissions | Anonymous for register/login; `[Authorize]` for logout/me |

**Remaining**: password-reset API wrapper (Razor flow exists, not yet exposed as
JSON), email-verification link flow.

## User Profile — ⬜ Not started (new)

| | |
|---|---|
| DB Tables | existing `AppUser` columns (`FullName`, `SmallPhoto`, `MediumPhoto`, `MobileNumber`, `DOB`) — no new table |
| Entities | existing `UserInfo` |
| DTOs | new `Contracts/ProfileDtos.cs` — `ProfileDto`, `UpdateProfileRequest`, `ChangePasswordRequest` |
| Service | new `IProfileService`/`ProfileService` in `MatchCut.Api/Services/` — thin, calls existing `AppUser` CRUD + `PasswordService` for change-password |
| Controller | new `ProfileApiController` (`api/profile`) |
| Endpoints | `GET /`, `PUT /`, `POST /avatar` (reuses `FileUploadController`), `POST /change-password` |
| Validation | Current-password match required for change-password; avatar file type/size via existing `ImageValidation` |
| Permissions | `[Authorize]`, self-only (no ownership ambiguity — always the current user) |

## Movies — ✅ Built

Admin CRUD (`MovieController`), public read API (`MoviesApiController`:
list/featured/trending/by-genre/by-ids/detail-by-slug). Schema: `Movies` +
`MovieTrailers` + `MovieImages` + join tables. **Remaining**: none for Phase 1
scope — this module is feature-complete for read access; write access is
admin-only by design (consumers don't create movies).

## Genres / Languages / Streaming Platforms — ✅ Built

Admin CRUD (`MovieCatalogController`), public read API (`CatalogApiController`:
`/genres`, `/languages`, `/age-ratings`, `/platforms`, `/content-descriptors`).
**Remaining**: none.

## Watch Status — 🟡 Schema + service built, API not exposed

| | |
|---|---|
| DB Table | existing `UserWatchStatus` (UserID, MovieID, Status, ProgressPercentage, LastWatchedPositionSeconds, CompletedDate, UpdatedOn — composite PK) |
| Entity | existing `UserWatchStatusInfo` (`ModelEntities/UserMovieEntities/`) |
| DTOs | new `Contracts/WatchStatusDtos.cs` — `WatchStatusDto`, `SetWatchStatusRequest` |
| Service | existing `IUserMovieDataService.SetWatchStatusAsync/GetWatchStatusAsync/GetByStatusAsync` — reused as-is |
| Controller | new `WatchStatusApiController` (`api/watch-status`) |
| Endpoints | `PUT /{movieId}` (upsert status/progress), `GET /{movieId}`, `GET /?status=Watching` (list by status) |
| Validation | Status must be one of the 5 known values (§Part 3); progress 0–100 |
| Permissions | `[Authorize]`, ownership via `CurrentUserId` |

Full field list in **Part 3** below, per the user's explicit spec.

## Watch History — 🟡 Schema + service built, API not exposed

| | |
|---|---|
| DB Table | existing `UserWatchHistory` (append-only) |
| Entity | existing `UserWatchHistoryInfo` |
| DTOs | new `WatchHistoryDto` |
| Service | existing `IUserMovieDataService.RecordWatchHistoryAsync/GetRecentlyViewedAsync` |
| Controller | new endpoint on `WatchStatusApiController` or its own `HistoryApiController` (`api/history`) — recommend the latter for clarity |
| Endpoints | `POST /` (record a view — or fold into the movie-detail endpoint's existing analytics log), `GET /recent?take=20` |
| Permissions | `[Authorize]` |

## Watchlist — 🟡 Schema + service built, API not exposed

| | |
|---|---|
| DB Table | existing `UserWatchlist` |
| Service | existing `IUserMovieDataService.AddToWatchlistAsync/RemoveFromWatchlistAsync/GetWatchlistAsync` |
| Controller | new `WatchlistApiController` (`api/watchlist`) |
| Endpoints | `GET /`, `POST /{movieId}`, `DELETE /{movieId}` |
| Permissions | `[Authorize]`, ownership via `CurrentUserId` |

This is the single highest-value new endpoint set — it directly unblocks the
frontend's largest known gap (watchlist is currently `localStorage`-only).

## Favorites — 🟡 Schema + service built, API not exposed

Identical shape to Watchlist (`UserFavorites` table,
`AddFavoriteAsync/RemoveFavoriteAsync/GetFavoritesAsync`, new
`FavoritesApiController` at `api/favorites`, same endpoint shape). Also directly
feeds the frontend's taste-profile genre-overlap calculation
(`getFavoriteGenreIds`), currently computed from `localStorage` ids.

## Reviews — 🟡 Schema + admin moderation built, public API not exposed

| | |
|---|---|
| DB Table | existing `MovieReviews` (Rating 1–10, ReviewText, IsApproved) |
| Admin | existing `MovieReviewController` (`PendingReviewList`, approve/reject) |
| Service | existing `IUserMovieDataService.SaveReviewAsync/GetReviewsForMovieAsync/GetPendingReviewsAsync` |
| Controller | new `ReviewsApiController` (`api/reviews`) |
| Endpoints | `POST /` (create, `IsApproved=false` until moderated), `GET /movie/{movieId}` (approved only), `GET /mine`, `DELETE /{id}` (own review only) |
| Validation | `[Range(1,10)]` already on the entity; one review per user per movie already enforced by a unique index |
| Permissions | Write requires `[Authorize]` + ownership; read is anonymous-friendly (approved reviews only) |

## Ratings — folded into Reviews

The schema already models rating as a field on `MovieReviews` (not a separate
"ratings" table) — a review *is* a rating with optional text. No separate
Ratings module is needed; keep it this way rather than introducing a parallel
table, which would just fragment "what does this user think of this movie" across
two places for no benefit.

## Recommendations — ⬜ Client-side today, needs a server-side home

| | |
|---|---|
| DB Tables | none new — reads `Movies` + joins, same data the client already fetches |
| Service | new `LogicLayes/Services/Recommendations/IRecommendationService` — port `frontend/src/lib/matchcut/confidence.ts` + `recommend.ts`'s scoring logic (taste match / completion proxy / runtime fit) into C#, operating over `IMovieService.GetMoviesPagedAsync`-style queries instead of a full client-side fetch |
| Controller | new `RecommendationsApiController` (`api/recommendations`) |
| Endpoints | `GET /?time=2hr&moods=comfort,comedy` — returns a confidence-ranked shortlist server-side, same shape the frontend already renders (`ResultCard`) |
| Validation | time/mood values validated against the known enum lists |
| Permissions | Works anonymously (uses request-supplied context) but personalizes further via `CurrentUserId`'s favorites/watch-history when authenticated |

**Why this matters**: today the frontend fetches the *entire* published movie
catalog and ranks it client-side. That's fine at 10 seed movies; it stops
scaling the moment the catalog is real-sized. Moving this server-side is the
correct next step architecturally, independent of catalog size — it's listed
here as a Phase 2 backend task, not a "someday" item.

## Banners — 🟡 Schema extended, public API not exposed

| | |
|---|---|
| DB Table | existing `BannerContent`, extended with `CampaignStartDate/EndDate/CTAText/CTAUrl` |
| Service | new thin read method on a new `IBannerService` (LogicLayes) — or, if banners stay purely content (no MatchCut-specific logic), a direct read inside a new `BannersApiController` calling the existing generic banner CRUD service. Recommend the former for consistency with every other module's layering. |
| Controller | new `BannersApiController` (`api/banners`) |
| Endpoints | `GET /active` — filters `CampaignStartDate/EndDate` against `GETDATE()`, `IsDeleted=0` |
| Permissions | Anonymous |

## Sponsors — 🟡 Admin CRUD built, public API not exposed

| | |
|---|---|
| DB Tables | existing `Sponsors`, `SponsoredMovies` |
| Admin | existing `SponsorController` |
| Service | existing `ISponsorService.GetActiveSponsorsAsync/GetSponsorDetailsAsync` |
| Controller | new `SponsorsApiController` (`api/sponsors`) |
| Endpoints | `GET /active`, `GET /{id}` (includes `SponsoredMovieIds` for "sponsored" badges on movie cards) |
| Permissions | Anonymous |

## Notifications — ⬜ Greenfield

| | |
|---|---|
| DB Table | **new** `Notifications` (`NotificationID` PK, `UserID` FK nullable [null = broadcast-to-all], `Type` nvarchar [SystemAlert/ReviewApproved/NewFeature/etc.], `Title`, `Message`, `LinkUrl` nullable, `IsRead` bit, `ReadOn` datetime null, `CreatedOn`) — follows the same idempotent-script convention as every other MatchCut table |
| Entity | new `NotificationInfo : CrudCommonInfo` in a new `ModelEntities/NotificationEntities/` |
| Service | new `LogicLayes/Services/Notifications/INotificationService` — `CreateAsync`, `GetForUserAsync`, `MarkReadAsync`, `MarkAllReadAsync` |
| Admin | new, small `NotificationController` (compose a broadcast or targeted notification) — reuses the standard admin CRUD screen pattern |
| Controller | new `NotificationsApiController` (`api/notifications`) |
| Endpoints | `GET /` (mine, paged), `POST /{id}/read`, `POST /read-all` |
| Permissions | `[Authorize]` for all consumer endpoints; admin compose screen behind the existing RolePermission matrix |

**Scope note**: Phase 1 is in-app notifications only (no push/email delivery
channel modeled) — matches "Future Features: push/email notifications" being
explicitly deferred in the status doc.

## Analytics — 🟡 Event logging built, only one event type wired

| | |
|---|---|
| DB Table | existing `AnalyticsEvents` (bigint identity, append-only, no `CrudCommonInfo`) |
| Service | existing `IAnalyticsService.LogEventAsync/GetEventCountsAsync/GetMostViewedMoviesAsync` |
| Remaining | wire `LogEventAsync` calls into every endpoint listed in Part 6 (Search, RecommendationClick, BannerClick, WatchlistAdd, MovieCompleted) — currently only `MovieView` fires, from `MoviesApiController`'s detail endpoint |
| Permissions | Write path is internal (called by other controllers, not client-invoked directly); no public "log an event" endpoint is planned — prevents trivial event-spoofing from the client |

## Reports — ⬜ Greenfield (read-only layer over existing data)

| | |
|---|---|
| DB Table | none required for v1 — every report is a query over `AnalyticsEvents` + `Movies`/`Genres`/`MovieReviews`. Optional future `ReportSnapshots` table only if daily-rollup caching becomes necessary for performance. |
| Service | new `LogicLayes/Services/Reports/IReportService` — `GetTopMoviesAsync`, `GetTopGenresAsync`, `GetTopPlatformsAsync`, `GetSearchTermsAsync`, `GetRetentionSummaryAsync` |
| Admin | new admin dashboard screen(s) under a `ReportController`, rendering charts/tables from `IReportService` — reuses the admin theme, no new charting library needed beyond what's already in the admin theme bundle (check `wwwroot/AdminSide` for an existing chart lib before adding one) |
| API | optional `ReportsApiController` only if these need to surface outside the admin dashboard (e.g., a future partner-facing dashboard) — **not needed for Phase 1**, admin-only Razor views are sufficient |
| Permissions | Admin-only, standard RolePermission-gated |

---

# Part 3 — Watch Status (field-level detail)

Per-user, per-movie state, already fully modeled in `UserWatchStatus`:

| Field | Type | Notes |
|---|---|---|
| Status | one of: Want To Watch / Watching / Completed / Dropped / Rewatching | `WatchStatusValue` constants already defined (`ModelEntities/MovieEntities/MovieLookupEntities.cs`) |
| Favorite | bool | **Not** on this table — favorites are their own table/relation (`UserFavorites`), deliberately separate from watch status since a movie can be favorited without any watch-status set yet, and vice versa |
| Last Watched | — | Represented by `UpdatedOn` on this table combined with `UserWatchHistory`'s append-only log for a full timeline, not a single field |
| Completed Date | datetime, nullable | `CompletedDate` — set automatically when `Status` transitions to `Completed` (already the service logic in `SetWatchStatusAsync`) |
| Progress | decimal(5,2) | `ProgressPercentage`, plus `LastWatchedPositionSeconds` for resume-playback-style precision |
| Rating | — | **Not** on this table — rating lives on `MovieReviews` (a rating is really "did you review it," see §Ratings above); watch status intentionally doesn't duplicate it |
| Notes | — | **Gap**: no free-text personal-notes field exists today. If wanted, add nullable `Notes nvarchar(max)` to `UserWatchStatus` — small, additive, idempotent migration, not yet built. Flagged here per the explicit spec rather than silently added. |

---

# Part 4 — Movie Data: dual-source architecture (TMDb primary / CMS secondary)

**Goal**: the frontend should never need to know or care whether a given movie's
data originated from TMDb or was entered directly in the CMS.

**Design**: introduce a nullable `TmdbId int NULL` column on `Movies` (idempotent
`ALTER TABLE ... ADD` if not exists, following the exact pattern already used to
extend `BannerContent`). A new `LogicLayes/Services/Movies/ITmdbSyncService`
(net-new, TMDb-specific) periodically or on-demand pulls TMDb data and **upserts**
into the existing `Movies` table (matched by `TmdbId` when present, falling back
to slug matching for CMS-originated titles) — it writes through the *same*
`IMovieService.SaveMovieAsync` path the admin CRUD screens already use, so there
is exactly one write path into `Movies` regardless of source. CMS-entered fields
always win on conflict (an admin manually editing a synced movie's overview
should not have that edit silently overwritten by the next sync) — implemented as
a simple "only overwrite fields the CMS user hasn't touched" rule, tracked via a
new `IsManuallyEdited bit` flag set the moment an admin saves a movie through the
UI.

**Switching mechanism**: a single config flag
(`AppSettings` row, e.g. `MovieDataSource = "TMDb" | "CMS"`, read via the existing
`GetAppSetting` pattern) controls whether `ITmdbSyncService` runs at all. With it
off, the system behaves exactly as it does today (100% CMS-entered). With it on,
new movies get created/enriched from TMDb but are still served through the exact
same `IMovieService`/`MoviesApiController`/`MovieMapper` path — **the frontend
and the API contract never change** regardless of which mode is active. This is
the concrete mechanism for "architecture should allow switching without touching
the frontend."

**Not built yet** — this is a design, not implemented code. Recommended as a
Milestone 6+ item (see roadmap), after the core consumer API (watchlist/reviews/
recommendations) ships, since it's additive to the catalog rather than a
blocker for anything else.

---

# Part 5 — Monetization architecture (Phase 1)

| Concern | Design |
|---|---|
| Sponsored banners | Existing `BannerContent` (extended) — a banner with `CTAText/CTAUrl` and campaign dates. Served via new `GET /api/banners/active`. |
| Featured collections | Reuses `MovieCategories` (already modeled as "curatorial groupings distinct from Genre") + `Movies.IsFeatured` — a "collection" is a category with `IsFeatured` movies in it. No new table. |
| Advertisements | Modeled the same as Sponsors — `Sponsors` + `SponsoredMovies` already covers "this movie card carries a sponsor badge/logo." A separate generic ad-slot system (non-movie-attached banner ads) is **not** built — only `BannerContent` covers that today, sufficient for Phase 1. |
| Campaign tracking | **Gap**: no impression/click counting exists yet. Design: every banner/sponsor render fires `AnalyticsEvents` (`BannerClick`, and a new `BannerImpression` type) via the existing `IAnalyticsService.LogEventAsync` — no new table, this is exactly what `AnalyticsEvents.MetadataJson` was designed for (store `{sponsorId, campaignId}` there). |
| Analytics (campaign performance) | `IReportService.GetCampaignPerformanceAsync(sponsorId)` — a new query method over `AnalyticsEvents`, admin-only, surfaced on the Sponsor detail admin screen. |
| Referral links | **Gap, greenfield**: no referral mechanism exists. Design: a `ReferralCode nvarchar(20) NULL` column on `AppUser` (idempotent add) + a `ReferralSignups` table (`ReferralCode`, `NewUserID`, `SignedUpOn`) if/when this becomes a real Phase 1 priority — not built, flagged as designed-not-implemented. |
| Premium subscriptions (future) | Nothing built, nothing should be. The one thing worth doing *now* to not block it later: keep `RoleID`/permission checks generic enough that a future "Premium" role slots into the existing single-role-per-user model without a schema change — already true, no action needed. |

---

# Part 6 — Analytics tracking spec

All of these use the existing `AnalyticsEvents` table
(`EventType`, `UserID` nullable, `MovieID` nullable, `MetadataJson`, `CreatedOn`)
and the existing `IAnalyticsService.LogEventAsync(eventType, userId, movieId,
metadataJson)` — no schema change needed, only wiring up the call sites that
don't exist yet:

| Tracked event | EventType constant | Fires from | Status |
|---|---|---|---|
| Movie views | `MovieView` | `MoviesApiController.Details` | ✅ built |
| Searches | `Search` | new: `MoviesApiController.Index` (the search-query param path) | ⬜ not wired |
| Recommendation clicks | `RecommendationClick` | new: `RecommendationsApiController` when a returned card is opened (client tells the API via a lightweight `POST /api/recommendations/{movieId}/click`) | ⬜ not wired |
| Banner clicks | `BannerClick` | new: `BannersApiController` | ⬜ not wired |
| Watchlist additions | `WatchlistAdd` | new: `WatchlistApiController.Add` | ⬜ not wired |
| Completed movies | `MovieCompleted` | new: `WatchStatusApiController` when `Status` transitions to `Completed` | ⬜ not wired |
| Watch duration | — | **Gap**: no duration field is modeled anywhere (`LastWatchedPositionSeconds` is a position, not a session duration). If needed, add to `MetadataJson` on a new `WatchSession` event rather than a new column — flagged, not built. |
| Most selected moods / genres | derived, not a raw event | `IReportService` aggregates from `AnalyticsEvents.MetadataJson` (mood/genre context should be included in the `Search`/`RecommendationClick` event's metadata) — reporting logic, not new tracking |
| Most popular streaming services | derived | `IReportService` aggregates `MoviePlatforms`/`SponsoredMovies` against view/click events |
| User retention | derived | `IReportService.GetRetentionSummaryAsync` — cohort query over `AppUser.AddedOn` vs. `AnalyticsEvents.CreatedOn`/`UserWatchHistory` recency, no new tracking needed, pure reporting |

---

# Part 7 — Implementation Roadmap

## Milestone 1 — Database
- **Tasks**: `Notifications` table script; `TmdbId`/`IsManuallyEdited` columns on
  `Movies` (idempotent `ALTER TABLE`); optional `Notes` column on
  `UserWatchStatus` if approved; optional `ReferralCode`/`ReferralSignups` if
  monetization referral is prioritized this phase.
- **Dependencies**: none — can start immediately.
- **Estimated effort**: 0.5 day.
- **Risks**: low — every change is additive/idempotent, matches the existing
  script convention exactly.
- **Deliverables**: `scripts/matchcut-notifications-schema.sql` (+ any of the
  optional column scripts above), run and verified idempotent (run twice).

## Milestone 2 — Authentication
- **Tasks**: password-reset API wrapper (`POST /api/auth/forgot-password`,
  `POST /api/auth/reset-password`, reusing the existing Razor reset flow's
  underlying logic); email-verification link flow if prioritized.
- **Dependencies**: none — `AuthApiController`/`IAuthService` already exist.
- **Estimated effort**: 1 day.
- **Risks**: low.
- **Deliverables**: two new endpoints, frontend Login/Register/Reset screens
  (frontend work, tracked separately in the status doc's "Frontend Remaining").

## Milestone 3 — Movie APIs
- **Status**: already complete (`MoviesApiController`, `CatalogApiController`).
- **Tasks this phase**: none required; optional — add `TmdbId` support to
  `MovieMapper` once Milestone 6 (TMDb sync) lands.
- **Dependencies**: none.
- **Estimated effort**: 0.
- **Risks**: none.
- **Deliverables**: n/a — already shipped.

## Milestone 4 — User APIs
- **Tasks**: `ProfileApiController`, `WatchlistApiController`,
  `FavoritesApiController`, `WatchStatusApiController`, `HistoryApiController`,
  `ReviewsApiController` — all thin controllers over **existing**
  `IUserMovieDataService` methods (no new business logic, only new HTTP
  surface + DTOs/mappers).
- **Dependencies**: Milestone 1 only if `Notes` field is approved for Watch
  Status; otherwise none.
- **Estimated effort**: 3–4 days (six controllers, each small, but six sets of
  DTOs/mappers/validation add up).
- **Risks**: low-medium — this is the highest-value milestone (unblocks the
  frontend's biggest gap) and touches the most new files; the main risk is
  scope creep into frontend wiring, which should stay a separate milestone.
- **Deliverables**: 6 new controllers, `ApiResponse<T>`-consistent, all
  `[Authorize]` + ownership-checked, manually verified against a real logged-in
  session.

## Milestone 5 — Recommendations
- **Tasks**: port `confidence.ts`/`recommend.ts`'s scoring algorithm into
  `IRecommendationService` (LogicLayes); new `RecommendationsApiController`.
- **Dependencies**: Milestone 4 (uses favorites/watch-history for
  personalization when authenticated).
- **Estimated effort**: 2 days (the algorithm is already fully specified and
  tested client-side — this is a port, not a design exercise).
- **Risks**: medium — must produce ranking results consistent with what the
  frontend currently computes client-side, or the frontend's own copy needs to
  be deleted in the same change to avoid two divergent implementations existing
  simultaneously.
- **Deliverables**: `GET /api/recommendations`, frontend swapped to call it
  (removes `frontend/src/lib/matchcut/confidence.ts` + `recommend.ts`'s
  client-side ranking, keeping only display logic).

## Milestone 6 — CMS Integration (TMDb dual-source)
- **Tasks**: `TmdbId`/`IsManuallyEdited` columns (Milestone 1);
  `ITmdbSyncService`; `AppSettings` `MovieDataSource` flag; admin screen to
  trigger/review syncs.
- **Dependencies**: Milestone 1.
- **Estimated effort**: 3 days (TMDb API integration + conflict-resolution
  logic + admin review UI).
- **Risks**: medium — TMDb API rate limits and data-shape drift are external
  risks outside this codebase's control; conflict-resolution logic (CMS edits
  winning over sync) needs careful testing to avoid silently clobbering admin
  content.
- **Deliverables**: working TMDb sync behind a config flag, defaulting **off**
  (CMS-only) until explicitly enabled.

## Milestone 7 — Frontend Integration
- **Tasks**: Login/Register UI; wire `/api/auth/*`; replace `localStorage`
  watchlist/favorites/watch-status with the new Milestone 4 endpoints; reviews
  UI; banner/sponsor rendering on Home.
- **Dependencies**: Milestones 2, 4, and (for banners) the Banners endpoint
  design in Part 2.
- **Estimated effort**: 5–6 days — this is genuinely the largest single
  milestone, since it touches most existing frontend screens.
- **Risks**: medium — the ID-type/data-source migration pattern is already
  proven (movies went through this exact process already), but auth-state
  replacement touches every screen that reads `useUserStore`.
- **Deliverables**: fully server-persisted user state; no `localStorage`
  fallback remaining for anything user-specific.

## Milestone 8 — Testing
- **Tasks**: manual end-to-end verification pass across every new endpoint
  (already the practice used throughout this project — real browser + real DB,
  not mocked); no automated test suite exists in this solution today, and
  introducing one (xUnit + a test project) is itself a scoped task, not a
  byproduct of other milestones.
- **Dependencies**: Milestones 2–7 complete.
- **Estimated effort**: 2 days manual verification; +3–4 days if an automated
  suite is explicitly wanted (recommend scoping that as its own decision, not
  bundled silently into this milestone).
- **Risks**: low for manual verification; the real risk is **not** having
  automated regression coverage going into a growing codebase — worth a
  deliberate yes/no decision rather than defaulting to "no tests."
- **Deliverables**: a verification checklist run against a staging-like local
  environment; optionally, a new `MatchCut.Api.Tests` project.

## Milestone 9 — Deployment
- **Tasks**: hosting decision for both backend processes + the frontend;
  reverse-proxy config (the original architecture decision: both apps behind
  one domain, `/` → Next.js, `/api` → `MatchCut.Api`, admin CMS on its own
  path/subdomain); environment-specific `appsettings.Production.json`
  (currently only a single `appsettings.json` exists); CI/CD pipeline (the
  `.github/` folder exists but is empty).
- **Dependencies**: all functional milestones should be substantially done
  first — deployment infra work benefits from a stable target.
- **Estimated effort**: 3–5 days depending on chosen host (Azure App Service,
  a VPS, containers — not decided yet, out of scope for this document).
- **Risks**: high relative to effort — this is the first time either backend
  process runs outside a local dev machine; connection strings, Data
  Protection key persistence (now genuinely needed for a multi-instance
  production deployment, unlike the local dev two-process case), and file
  upload storage (local disk today — won't survive a container restart/scale-out
  without a real volume or blob storage) all need real decisions.
- **Deliverables**: a documented, reproducible deploy for both backend
  processes and the frontend.

## Milestone 10 — Production Launch
- **Tasks**: final content pass (replace the 10 seed movies with a real
  catalog, or confirm TMDb sync is live), monitoring/alerting wired up (see
  status doc's Monitoring gap), a rollback plan.
- **Dependencies**: Milestone 9.
- **Estimated effort**: 1–2 days plus buffer.
- **Risks**: standard launch risk — mitigated by everything above already
  having been verified end-to-end locally before this point.
- **Deliverables**: live product.

---

# Recommendation: implementation order

Build in this order, not the milestone numbering above (numbering follows the
user's requested categories; actual dependency order differs slightly):

1. **Milestone 1 (DB)** — trivial, unblocks everything else, do first.
2. **Milestone 4 (User APIs)** before Milestone 2's extras — the core
   watchlist/favorites/watch-status/reviews endpoints are higher-value than
   password-reset polish, and Milestone 5 (Recommendations) depends on them.
3. **Milestone 2 (Auth remainder)** — small, do alongside or right after
   Milestone 4 since Milestone 7 (frontend) needs a complete auth surface
   before it can replace `localStorage` state.
4. **Milestone 5 (Recommendations)** — depends on Milestone 4, and removing the
   client-side duplicate ranking logic should happen in the same change that
   ships the server-side version, not later.
5. **Milestone 7 (Frontend Integration)** — the single biggest unlock in
   user-visible terms; do this before Milestone 6, since TMDb sync only
   improves catalog *size*, not the product's core loop, which is already
   waiting on real auth/watchlist.
6. **Milestone 6 (TMDb sync)** — once the core consumer loop is real, expand
   the catalog.
7. **Milestone 8 (Testing)** — run continuously in practice (manual
   verification after each milestone, as has been the pattern throughout this
   project), but treat the "add automated tests?" decision as due once the API
   surface stabilizes after Milestone 5, not deferred to the very end.
8. **Milestone 9 → 10 (Deployment → Launch)** — last, once the above is stable.

**Why this order keeps the project stable, maintainable, and scalable**: every
step either (a) unblocks a real, already-identified frontend gap
(Milestones 1, 4, 2, 7), (b) removes a known duplicated-logic risk before it
compounds (Milestone 5's client/server ranking consolidation), or (c) is
additive and safely deferrable (Milestone 6's catalog expansion, Milestone 8's
automated-test decision). Nothing in this order requires re-touching a module
already shipped in an earlier step — each milestone's endpoints are built once,
directly against the existing `LogicLayes` services, with no throwaway
scaffolding at any point.
