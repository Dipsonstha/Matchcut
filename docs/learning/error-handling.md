# Error Handling & Response-Format Consistency

**Grounded in:** the two fixes made to `MatchCut.Api` right after the Phase 0
audit — `Program.cs` (cookie-auth challenge events, `[ApiController]` invalid-
model-state factory) and `Contracts/AuthDtos.cs` (`RegisterRequest` validation).

## The problem, concretely

Before this fix, `MatchCut.Api` had **three different shapes** a client could
receive for "this request failed," depending on *where in the pipeline* the
failure happened:

| Failure happens... | Old response |
|---|---|
| Inside a controller action, a business rule fails (e.g. "movie not found") | `200` + `{"success":false,"data":null,"message":"..."}` — the `ApiResponse<T>` envelope |
| Before any controller runs — cookie auth middleware rejects an unauthenticated request | `401` + **empty body** |
| Before any controller runs — `[ApiController]`'s automatic model validation rejects a malformed request | `400` + ASP.NET Core's default `ProblemDetails` JSON (`{"type":"...", "title":"...", "status":400, "errors": {...}}`) |

Three shapes for one concept ("the request failed") is a real bug class, not
a style nitpick: a frontend that does
`const body = await response.json(); if (!body.success) { ... }` works for
row 1, **throws inside the frontend's own error handling** for row 2 (there's
no JSON to parse), and silently misreads row 3's `errors` field as if it were
`message`.

## Why this happens in ASP.NET Core specifically

`ApiResponse<T>` is a convention **you** built (`Contracts/ApiResponse.cs`) —
nothing in the framework knows it exists. Two framework features run *before*
your controller code ever executes and don't know about your convention
either:

1. **Cookie authentication's `Events.OnRedirectToLogin`/`OnRedirectToAccessDenied`**
   — these fire from authentication middleware, which sits earlier in the
   pipeline than routing/MVC. By default they just set a status code because
   the *original* use case for cookie auth is a website redirecting to a login
   *page*, not an API returning JSON — MatchCut.Api had already overridden
   the redirect-to-HTML-page behavior (good — see the code comment explaining
   why), but stopped at "set the status code" without also writing a body.

2. **`[ApiController]`'s automatic model validation** — this is a genuinely
   useful feature (you get free 400s for `[Required]`/`[EmailAddress]`
   violations without writing `if (!ModelState.IsValid)` in every action) but
   its *default* response shape is `ProblemDetails`, a real IETF standard
   (RFC 9110) — reasonable as a framework default, wrong for a codebase that's
   already standardized on a different envelope.

**The lesson**: "add a middleware/global exception handler" is necessary but
not sufficient for response consistency. `ExceptionHandlingMiddleware` (which
MatchCut.Api already had) only catches exceptions that reach it — it cannot
catch responses that authentication middleware or model-validation short-
circuiting already wrote and returned *before* your middleware or your
controller ever runs. You have to find and override **every** short-circuit
point in the pipeline, not just add one catch-all at the end.

## The fix, and why each piece works

```csharp
options.Events.OnRedirectToLogin = context =>
    WriteApiFailAsync(context.Response, StatusCodes.Status401Unauthorized, "Unauthorized");
```
Writes the same `ApiResponse<object>.Fail(...)` shape everything else uses,
directly to the `HttpResponse`, because at this point in the pipeline there's
no controller/`ApiControllerBase` instance to call `ApiFail(...)` on — you're
below MVC entirely.

```csharp
options.InvalidModelStateResponseFactory = context => {
    var firstError = context.ModelState.Values.SelectMany(v => v.Errors)...;
    return new BadRequestObjectResult(ApiResponse<object>.Fail(firstError));
};
```
`ConfigureApiBehaviorOptions` is the framework's documented extension point for
replacing exactly this behavior — not a hack, the intended way to customize it.

**A subtlety worth remembering**: `JsonSerializer.Serialize(...)` called
directly (as `WriteApiFailAsync` does) uses `JsonSerializerOptions.Default`,
which is **PascalCase**, not the camelCase every other endpoint's response
uses (MVC's controller-return-value path applies camelCase automatically via
`AddControllers()`'s default JSON options — but that path isn't involved here,
since you're writing to the response manually). Forgetting
`new JsonSerializerOptions(JsonSerializerDefaults.Web)` here would have
"fixed" the inconsistency between response *shapes* while introducing a new,
sneakier inconsistency in *casing* — the kind of bug that's invisible until a
frontend's `body.success` is `undefined` because the real key was `Success`.

## The validation gap this also closed

`RegisterRequest` had no `[Required]`/`[EmailAddress]`/length attributes at
all — every field was `string = string.Empty`. `[ApiController]`'s automatic
validation has nothing to enforce if the DTO doesn't declare any rules; an
empty-string email would sail through model binding and only fail (if it
failed at all) deep inside the legacy stored-procedure registration path, with
whatever error message *that* layer happened to produce — effectively
undefined behavior from the API consumer's point of view.

**The lesson**: `[ApiController]`'s free validation is opt-in per property,
not automatic for "any DTO." A DTO with no attributes validates everything as
always-valid. This is easy to miss because the *endpoint* still "has
validation" in a loose sense (something eventually rejects a truly empty
email) — it's just validation with no defined contract, at the wrong layer,
with an unpredictable message.

## Applying this going forward

Every one of the six Phase 1 controllers (Profile, Watchlist, Favorites,
Watch Status, History, Reviews) inherits this fix for free — the
`InvalidModelStateResponseFactory` and cookie-auth-challenge body are
pipeline-wide, not per-controller. The only thing to keep doing consistently:
**every new request DTO needs real `[Required]`/`[Range]`/etc. attributes at
the point it's defined**, not "we'll validate it in the service layer later" —
otherwise each new module reintroduces the same silent-gap pattern
`RegisterRequest` had.

## What to be able to explain in an interview

- Why "add a global exception handler" doesn't fully solve API response
  consistency (middleware ordering — some framework behaviors short-circuit
  *before* your handler runs).
- The difference between an *authentication* challenge (401 — "I don't know
  who you are") and an *authorization* failure (403 — "I know who you are,
  you're not allowed") and why ASP.NET Core cookie auth has two separate
  events for them.
- Why `[ApiController]`'s automatic model validation is a feature you should
  actively verify your DTOs are compatible with (i.e. do they have any
  DataAnnotations at all?), not something you get by adding the attribute.
- The specific `JsonSerializer.Serialize` default-vs-Web casing trap and why
  it's a real bug (breaks camelCase-only clients silently) rather than
  cosmetic.
