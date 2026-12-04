# API Contract Design, DTOs, Service Layer, and Database/User Modeling

**Grounded in:** the Profile module — `Contracts/ProfileDtos.cs`,
`Mapping/ProfileMapper.cs`, `Services/ProfileService.cs`,
`Controllers/ProfileApiController.cs`, and the two real bugs found while
testing it.

## Why a DTO exists at all (not "return the entity")

`ProfileDto` is not `AfterUserLogin` renamed. `AfterUserLogin` carries
`Password`, `PasswordSalt`, `PasswordFormat` — a password hash and the salt
used to produce it. Returning that entity directly from `GET /api/profile`
would ship a user's own password hash to their own browser on every profile
load. Not a *likely* exploit (it's *their own* hash), but it's needless
exposure or, in a future refactor by someone who doesn't know better,
`console.log`ed accidentally or cached somewhere in dev tools' network log —
DTOs exist specifically so "what the database happens to store" and "what a
client is allowed to see" are two different, deliberately-maintained shapes
that can't silently drift into leaking a field someone forgot was sensitive.

The same reasoning runs the other direction: `UpdateProfileRequest` has no
`RoleID` field. Not an oversight — a consumer must never be able to *supply*
their own role in a request body. If the DTO had a `RoleID` property,
someone would eventually wire it straight into the update path (it's right
there, it looks like it belongs), and now a client can self-promote. Leaving
it off the DTO makes that mistake structurally harder to make, not just
"documented as not allowed."

## Why mapping lives in its own class, not on the DTO or in the controller

`IProfileMapper`/`ProfileMapper` exists for the same reason `IMovieMapper`
did: `AfterUserLogin → ProfileDto` is a distinct responsibility from "handle
an HTTP request" (controller's job) or "orchestrate whether this update is
even allowed to happen" (service's job). Concretely, `ProfileMapper` also
does one non-trivial thing — normalizing `SmallPhoto`/`MediumPhoto`'s
backslash Windows path separators into a forward-slash web URL. That's
translation logic, not a controller concern and not something a DTO's own
property getter should be silently doing. Keeping it in one place means if
avatar storage ever moves to a CDN with absolute URLs, exactly one file
changes.

## Why the service layer wraps `AppUserController` instead of inlining SQL

`ProfileService` never touches SQL. It calls
`new AppUserController().UpdateUserProfile(...)` — the *same* class the admin
CMS's Razor `AccountController` already calls. This is the actual "don't
duplicate the CMS" requirement made concrete: the alternative (write a new
Dapper query against `AppUser` directly from `MatchCut.Api`) would mean two
independent code paths that update the same table, which *will* drift apart
over time (a business rule added to one path silently doesn't apply to the
other — see the RoleID finding below for exactly this shape of bug, just
caught before it shipped instead of after).

## The API contract, and why each endpoint is shaped the way it is

```
GET    /api/profile                  - read-only, idempotent, safe to cache/retry
PUT    /api/profile                  - full replace of the editable fields (not PATCH -
                                        every editable field is required in the request,
                                        matching EditProfileInfo's own [Required] set,
                                        so there's no ambiguity about "fields not sent
                                        stay unchanged" vs "fields not sent get cleared")
POST   /api/profile/avatar            - not PUT: uploading a file isn't idempotent in the
                                        same sense (each call creates a new stored file
                                        with a unique name - calling it twice with the
                                        same image doesn't produce the same server state,
                                        which is the actual definition of "not idempotent")
POST   /api/profile/change-password   - POST, not PUT, for the same reason plus a
                                        stronger one: this endpoint has a side effect
                                        beyond "update a resource" (it invalidates
                                        knowledge of the old password everywhere) -
                                        modeling it as an action, not a resource update
```

Every response is `ApiResponse<T>` — including `change-password`'s success
case, which returns `ApiOk<object?>(null)`. Worth noting *why* that's not
just `Ok()`: a frontend that always does
`const {success, message} = await res.json()` should never need a
special-cased response parser for one specific endpoint just because that
endpoint has nothing to return. Consistency at the edges (even for
"successful, no data" cases) is what makes a typed frontend client (like
`lib/api/client.ts`) able to have one code path for every endpoint instead of
one per endpoint.

## Database/user modeling — what MatchCut inherited, and what that costs

`AppUser` isn't a clean, MatchCut-designed table — it's the CMS's original
user table, and it shows: `EditProfileInfo : CommonInfo`, and `CommonInfo`
carries ~15 fields (`BranchGUID`, `CompanyID`, `PermissionID`, `CoverImage`,
`ProductImage`, ...) that have nothing to do with a movie-watching consumer's
profile — they're there because `CommonInfo` is a shared base class used
across many unrelated CMS modules, not a purpose-built `EditProfileInfo`
model. This is a real, honest cost of "reuse the existing architecture
instead of building a parallel one": `ProfileService` has to know which of
`EditProfileInfo`'s ~20 inherited properties actually matter (`UserID`,
`RoleID`, `EmailID`, `FirstName`, `LastName`, `MobileNumber`, `DOB`, `Gender`)
and which are inert noise for this use case. The alternative — a clean,
MatchCut-only `Users` table — would avoid this, at the cost of exactly the
kind of duplication the whole project has been explicitly avoiding (a second
user table, a second registration path, a second password-hashing path). The
trade-off was made deliberately, not by accident, and this file documents the
cost so it doesn't look like sloppiness later: **a shared legacy base class
means every new consumer of it has to read the actual stored-proc body to
know which fields matter, because the C# type alone overstates what's really
used.**

## Two real bugs this milestone's testing found — read as case studies

**1. `usp_AppUser_Update` unconditionally overwrites `AppUserInRole.RoleID`.**
Found by reading the stored procedure's actual body (`sp_helptext`), not by
reading the C# — `EditProfileInfo` has a `RoleID` property (inherited from
`CommonInfo`), and if `ProfileService` had left it at its default (`0`,
since it's never set from `UpdateProfileRequest`), every single profile edit
would have silently reset the user's role. This is why the code fetches the
user's *current* role first and passes it straight through unchanged — the
API surface deliberately makes it impossible for a client to influence
`RoleID`, but the *service* still has to actively defend the value against
its own dependency's behavior, because the stored proc doesn't have an
"only update what changed" mode. **Lesson**: reading only the method
signature of code you're reusing is not enough when that code performs
side effects beyond what its name suggests (`UpdateUserProfile` sounds like
it only touches profile fields; it also touches role assignment).

**2. `PasswordManager.UserID` is not set internally by `CheckPassword`/
`SaveNewPassword`, despite the user id being passed as an explicit
parameter to `CheckPassword`.** This one wasn't caught by reading code at
all — it was caught by *executing* the change-password flow end to end and
independently verifying the new password worked and the old one didn't.
Reading the code alone looked correct: `CheckPassword(userId, passwordManager)`
takes the user id right there as a parameter. The actual bug was one layer
deeper — that parameter is used to fetch the *old* password hash and to set
`UpdatedBy`, but the *update* statement's `WHERE UserID=@UserId` clause reads
a *different* field (`passwordManager.UserID`, inherited from `CommonInfo`,
commented-out as its own property, easy to miss) that nothing sets
automatically. The stored procedure has no `@@ROWCOUNT` check, so updating
zero rows still reports success. **Lesson, the important one**: "the code
compiles and the method signature looks right" is not evidence a
multi-step write path actually persisted anything. The only way this class
of bug gets caught is running the real flow and checking the *end state*
(can you log in with the new password? does the old one now fail?) rather
than trusting the response envelope's `success: true`.
