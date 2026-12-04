using MatchCut.Api.Contracts;
using MatchCut.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MatchCut.Api.Controllers
{
    /// <summary>Issues MatchCut.Api's own cookie session for consumer end-users.
    /// Credential validation/creation is delegated entirely to IAuthService, which
    /// wraps the existing LogicLayes login/registration logic - nothing here
    /// re-implements password handling.</summary>
    [Route("api/auth")]
    public class AuthApiController : ApiControllerBase
    {
        private readonly IAuthService authService;

        public AuthApiController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await authService.RegisterAsync(request);
            if (!result.Success)
                return ApiFail(result.Message ?? "Registration failed");

            await SignInAsync(result);
            return ApiOk(ToProfile(result));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgentHeader = Request.Headers.UserAgent.ToString();
            var result = await authService.LoginAsync(request, ipAddress, userAgentHeader);
            if (!result.Success)
                return ApiFail(result.Message ?? "Invalid email or password", 401);

            await SignInAsync(result);
            return ApiOk(ToProfile(result));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return ApiOk<object?>(null);
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var profile = new UserProfileDto
            {
                Id = CurrentUserId ?? Guid.Empty,
                Email = User.FindFirst("EmailID")?.Value ?? string.Empty,
                FullName = User.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty,
                RoleName = User.FindFirst("RoleName")?.Value,
            };
            return ApiOk(profile);
        }

        private async Task SignInAsync(AuthResult result)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.FullName),
                new Claim("UserID", result.UserId.ToString()),
                new Claim("EmailID", result.Email),
                new Claim("RoleName", result.RoleName ?? string.Empty),
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        private static UserProfileDto ToProfile(AuthResult result) => new UserProfileDto
        {
            Id = result.UserId,
            Email = result.Email,
            FullName = result.FullName,
            RoleName = result.RoleName,
        };
    }
}
