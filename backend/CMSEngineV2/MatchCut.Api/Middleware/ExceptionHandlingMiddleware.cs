using MatchCut.Api.Contracts;
using System.Text.Json;

namespace MatchCut.Api.Middleware
{
    /// <summary>Catches unhandled exceptions from any controller and turns them into
    /// a consistent ApiResponse&lt;T&gt; JSON error, so individual controllers don't
    /// each need their own try/catch (Chain of Responsibility / cross-cutting concern
    /// kept out of the presentation layer).</summary>
    public sealed class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlingMiddleware> logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception processing {Path}", context.Request.Path);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                var body = ApiResponse<object>.Fail("An unexpected error occurred.");
                await context.Response.WriteAsync(JsonSerializer.Serialize(body, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                }));
            }
        }
    }
}
