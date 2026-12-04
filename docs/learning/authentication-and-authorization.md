# Authentication, Authorization, and Cookie Sessions

**Grounded in:** `MatchCut.Api/Controllers/AuthApiController.cs`,
`ProfileApiController.cs`, and live cookie testing done while building Profile.

## Authentication vs. authorization — not the same question

- **Authentication**: "who are you?" — answered once, at login, by verifying a
  password against a stored hash.
- **Authorization**: "are you allowed to do *this specific thing*?" — answered
  on **every** request, potentially differently for different actions.

MatchCut has two completely different authorization answers depending on which
process handles the request, and conflating them would be a real bug:

- **CMSEngineV2 (admin)**: authorization is a data-driven Role→URL matrix
  (`RolePermission` rows, checked by `ICheckPermission.HasPermission` on every
  request). "Can this role hit this admin URL" is the question.
- **MatchCut.Api (consumer)**: there is no role check at all on
  `ProfileApiController`. The only authorization question is "is there a valid
  session" (`[Authorize]`) — and then, separately, **ownership**: "does the
  thing being read/written belong to *this* session's user." That's a
  different mechanism (`RequireUserId()` + `WHERE UserID = @userId` inside the
  service layer), not a role check.

**Why this split, not one shared system**: the admin question is "which of a
small, fixed set of staff roles can reach this internal tool," a coarse,
per-URL check. The consumer question is "does record #4821 belong to whoever
is asking," a fine-grained, per-row check that a role-based matrix isn't
designed to answer efficiently (you'd need a permission row *per user per
resource*, which is a different model entirely — see "what happens at 100x"
below for where this reasoning would actually break).

## Identity vs. profile — two different questions living in one table

`AfterUserLogin`/`AppUser` mixes both:
- **Identity fields** (used to authenticate/authorize): `UserID`, `EmailID`,
  `Password`, `PasswordSalt`, `PasswordFormat`, `RoleID`.
- **Profile fields** (describe the person, don't gate anything): `FirstName`,
  `LastName`, `DOB`, `Gender`, `MobileNumber`, `SmallPhoto`/`MediumPhoto`.

`GET /api/auth/me` and `GET /api/profile` look similar but answer different
questions on purpose: `/me` reads straight from the **cookie's claims**
(cheap, no DB hit, "who does this session say I am") — see
`AuthApiController.Me()`. `/api/profile` hits the **database** via
`AppUserController.GetUserByUserID` (see `ProfileService.GetProfileAsync`)
because profile fields can change between login and now, and claims are a
point-in-time snapshot taken at sign-in, not a live view. A session that's
been open for hours would show a stale name via `/me` after a profile edit,
but a correct one via `/api/profile`. This is why both endpoints exist rather
than one replacing the other.

## Cookie-based authentication, concretely (not the textbook version)

What actually happens, verified live against the running process (not just
read from source):

1. `POST /api/auth/login` succeeds → `AuthApiController.SignInAsync` builds a
   `ClaimsPrincipal` with 4 claims (`Name`, `UserID`, `EmailID`, `RoleName`) →
   `HttpContext.SignInAsync(...)`.
2. ASP.NET Core's cookie middleware **encrypts and signs** that principal
   (using Data Protection, a framework service, not something MatchCut wrote)
   and sends it back as `Set-Cookie: .AspNetCore.Cookies=<opaque blob>`.
3. Every subsequent request that includes that cookie gets the principal
   **decrypted and re-attached to `HttpContext.User`** automatically, before
   any controller code runs — that's what makes `User.FindFirst("UserID")`
   (used by `ApiControllerBase.CurrentUserId`) work without MatchCut.Api
   touching the database on every single request just to know who's asking.
4. Verified live: the cookie has **no `Expires`/`Max-Age`** — a
   browser-session cookie, gone when the browser closes. `logout` sets
   `Expires: Thu, 01 Jan 1970` (a value in the past — this is the standard,
   only real way to tell a browser "delete this cookie now").

**Why cookies, not a bearer token (JWT) in a header, for this project
specifically**: a JWT would need to be stored somewhere on the client
(localStorage or a JS-readable cookie) and manually attached to every request
— more code, and a token in `localStorage` is readable by any JavaScript that
runs on the page (an XSS payload can steal it directly). The cookie here is
`httponly` (confirmed live: `Set-Cookie: ...; httponly`) — JavaScript
literally cannot read it, only the browser can, and only sends it back
automatically to the origin it came from. For a first-party web frontend
talking to its own backend (which is exactly MatchCut's shape — Next.js
calling `MatchCut.Api` through a same-origin dev proxy), cookies need less
code and are harder to steal via XSS. **Where this stops being the right
choice**: the moment there's a *native mobile app* or a *third-party
integration* consuming this API, cookie auth doesn't translate (no browser,
no automatic cookie jar) — that's genuinely a JWT/token use case. MatchCut
doesn't have that today; if it does later, that's a real reason to add a
second auth mechanism *alongside* cookies, not to rip cookies out.

## Ownership enforcement — the actual security mechanism, not a formality

Every Profile endpoint reads `RequireUserId()` (backed by the `UserID` claim)
and never accepts a user id from the request body or route. This isn't
stylistic — it's the entire security model for "user A can't touch user B's
data." Concretely, during testing: registering two users (A and B), then
calling `GET /api/profile` with each one's own cookie, returned each one's own
data and *only* their own data — there is structurally no parameter anywhere
in the request that could name a different user, so there's no input to
validate against, which is a stronger guarantee than "we check the id matches"
would be (nothing to forget to check).

## What happens at 10x / 100x scale

- **10x (maybe a few hundred concurrent users)**: nothing here changes. Cookie
  auth, claim-based `CurrentUserId`, and per-row ownership checks all scale
  fine — the cost per request is one Data Protection decrypt (cheap, in-memory,
  no DB call) plus whatever the endpoint's own DB query costs.
- **100x+ (real production traffic, multiple server instances behind a load
  balancer)**: the thing that breaks first is **not** this code, it's Data
  Protection key persistence. Right now (confirmed in the Phase 0 audit) keys
  are auto-generated per-process with no shared storage — fine for one dev
  machine, but if `MatchCut.Api` runs as 3 instances behind a load balancer
  and each generates its *own* key ring, a cookie encrypted by instance 1
  fails to decrypt on instance 2 → random logouts depending on which instance
  a request happens to hit. The fix (persist keys to a shared store — Redis,
  a DB table, or Azure Key Vault) is a known, standard ASP.NET Core pattern,
  not a redesign — but it has to be *decided and configured*, it doesn't
  happen automatically. This is exactly the kind of thing that's invisible in
  a single-instance dev setup and only shows up under real horizontal scale.
- **Role-based admin authorization** would need to change shape (not just
  scale) if MatchCut ever needed per-resource admin permissions (e.g. "this
  editor can only manage Genres, not Sponsors") — the current Role→URL matrix
  answers "can this role hit this URL" but not "can this role touch this
  specific row," the same limitation consumer ownership-checking already
  solves differently. Not a problem today (there's one admin role tier), but
  worth naming as a design boundary, not a bug.

## Failure scenarios worth knowing by name

- **Stale session, deleted account**: tested directly — delete a user's row
  while their cookie is still valid, then call `GET /api/profile`. Result:
  clean `404` (`"Profile not found"`), not a crash, not a leak of another
  user's data, not an unhandled exception. This matters because a real user
  could be deleted (by an admin, or a future account-deletion feature) while
  logged in elsewhere.
- **Cookie stolen via network sniffing**: mitigated by `Secure` in production
  (HTTPS-only — currently absent because dev runs over plain HTTP; this is a
  real thing to set before any real deployment, not optional).
- **Cookie stolen via XSS**: mitigated today by `httponly` — verified live.
- **CSRF (a malicious site tricks a logged-in browser into making a request to
  MatchCut.Api)**: cookie auth is *inherently* more exposed to this than a
  manually-attached bearer token, because browsers attach cookies
  automatically to any request to the right origin, including ones triggered
  by a different site. `SameSite=Lax` (confirmed live in the `Set-Cookie`
  header) blocks *cross-site* requests except top-level navigation, which
  covers most CSRF vectors for a JSON API (no `<form>` auto-submits). This is
  a real, current mitigation, not a gap — but worth being able to explain
  *why* `SameSite=Lax` specifically defends against CSRF, not just that it's
  set.
