using DapperCrud.Context;
using DapperCrud.Data;
using DapperCrud.ENUM;
using DapperCrud.InterfaceCRUD;
using LogicLayes.Services;
using MatchCut.Api.Contracts;
using MatchCut.Api.Extensions;
using MatchCut.Api.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // [ApiController]'s default invalid-model-state response is a
        // RFC 9110 ProblemDetails body - a third response shape alongside
        // ApiResponse<T> (used everywhere else) and the auth-challenge body
        // above. A client that only ever parses {success,data,message}
        // should never see a different shape, including on model-binding/
        // DataAnnotation validation failures (e.g. a missing RegisterRequest.Email).
        options.InvalidModelStateResponseFactory = context =>
        {
            var firstError = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Invalid request.";
            return new BadRequestObjectResult(ApiResponse<object>.Fail(firstError));
        };
    });
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<Microsoft.Extensions.Configuration.IConfiguration>(builder.Configuration);

// DapperCrud's CrudService<T> resolves its IDatabaseFactory through this static
// bootstrap (not constructor injection) - every process that uses it, including
// this one, must call this once before any request touches a service that uses
// CrudService<T>. Mirrors CMSEngineV2/Program.cs exactly.
ServiceProvider bootstrapProvider = builder.Services.BuildServiceProvider();
IDatabaseFactory dbFactory = DatabaseFactories.SetFactory(Dialect.SQLServer, bootstrapProvider);

// The legacy SQLHelpers stored-procedure path (used by AppUserController.RegisterUser,
// among others) reads its connection string from this static field rather than DI.
// Nothing in the solution currently sets it (the one call site that did is commented
// out), so any process that exercises that path - including this one, for /api/auth/register -
// must set it once at startup.
SQLHelper.SQLHandlerAsync.Connectionconfig = builder.Configuration.GetConnectionString("DatabaseConnection");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        // This is a JSON API, not a page-rendering site - an unauthenticated/
        // forbidden request should get a status code AND an ApiResponse body,
        // not an HTML redirect and not a bare empty-body status code. Every
        // other failure path in this API (see ExceptionHandlingMiddleware,
        // and every controller's ApiFail(...)) returns ApiResponse<T>; a
        // client that always parses {success,data,message} should never hit
        // a response that breaks that contract, including this one.
        options.Events.OnRedirectToLogin = context =>
            WriteApiFailAsync(context.Response, StatusCodes.Status401Unauthorized, "Unauthorized");
        options.Events.OnRedirectToAccessDenied = context =>
            WriteApiFailAsync(context.Response, StatusCodes.Status403Forbidden, "Forbidden");
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MatchCutFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Reuse the SAME LogicLayes service registrations the admin CMS uses
// (IMovieService, IUserMovieDataService, ISponsorService, IAnalyticsService, etc.)
builder.Services.AppServicesExtensions();

// This project's own services (mapping, auth)
builder.Services.AddMatchCutApi();

var app = builder.Build();

// Wires DapperCrud's .AutoFill() extension (used by every entity Save call) to the
// current request's claims for AddedBy/UpdatedBy stamping - same requirement as
// CMSEngineV2/Program.cs.
app.UseStaticHttpContext();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Serves wwwroot/media/avatars/* back out - AvatarStorage writes there, and
// without this the saved AvatarUrl would be a path nothing can actually fetch.
app.UseStaticFiles();

app.UseCors("MatchCutFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Writes a JSON ApiResponse<object>.Fail(...) body - used by the cookie
// authentication events above, which run before the MVC pipeline (no
// controller/ApiControllerBase available yet) so they can't use ApiFail(...).
// camelCase explicitly, to match the MVC JSON formatter's default casing
// every other endpoint's response already uses (this call bypasses that
// formatter entirely, so it doesn't inherit it automatically). Only runs on
// 401/403 auth challenges, not every request, so building fresh options here
// rather than threading a shared instance through is not worth the ceremony.
static async Task WriteApiFailAsync(HttpResponse response, int statusCode, string message)
{
    response.StatusCode = statusCode;
    response.ContentType = "application/json";
    var json = JsonSerializer.Serialize(ApiResponse<object>.Fail(message), new JsonSerializerOptions(JsonSerializerDefaults.Web));
    await response.WriteAsync(json);
}
