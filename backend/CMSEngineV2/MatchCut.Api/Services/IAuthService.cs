using MatchCut.Api.Contracts;

namespace MatchCut.Api.Services
{
    public class AuthResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? RoleName { get; set; }
    }

    /// <summary>Wraps the existing LogicLayes credential/registration logic
    /// (AppUserController.RegisterUser, BAccountController.Login) so MatchCut.Api
    /// never reimplements password hashing or user creation - only issues its own
    /// cookie session on top of the same result. Kept as an interface so the
    /// controller depends on an abstraction, not the concrete LogicLayes calls.</summary>
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterRequest request);
        Task<AuthResult> LoginAsync(LoginRequest request, string? ipAddress, string? userAgentHeader);
    }
}
