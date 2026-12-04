using MatchCut.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MatchCut.Api.Controllers
{
    /// <summary>Base for every MatchCut.Api controller. Inherits ControllerBase (not
    /// Controller) - this project never renders a view, so there's no reason to carry
    /// that capability.</summary>
    [ApiController]
    [Route("api/[controller]")]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected Guid? CurrentUserId
        {
            get
            {
                var claim = User.FindFirst("UserID")?.Value;
                return Guid.TryParse(claim, out var id) ? id : (Guid?)null;
            }
        }

        /// <summary>For [Authorize]-protected actions where a valid CurrentUserId is
        /// required, not optional (unlike e.g. MoviesApiController's anonymous-friendly
        /// analytics attribution). Throws only if [Authorize] let a request through
        /// without a "UserID" claim - a pipeline bug, not a normal request path - so
        /// ExceptionHandlingMiddleware turns it into a 500 rather than silently
        /// operating on Guid.Empty (which could otherwise read as "no owner" and leak
        /// across users). Defensive on purpose: see MATCHCUT_CURRENT_STATE.md's
        /// architectural-risks section on this exact failure mode.</summary>
        protected Guid RequireUserId() =>
            CurrentUserId ?? throw new InvalidOperationException(
                "CurrentUserId was null on an [Authorize]-protected action - the UserID claim is missing.");

        protected IActionResult ApiOk<T>(T data) => Ok(ApiResponse<T>.Ok(data));
        protected IActionResult ApiFail(string message, int statusCode = 400) =>
            StatusCode(statusCode, ApiResponse<object>.Fail(message));
    }
}
