using LogicLayes.BusinessController;
using MatchCut.Api.Contracts;
using ModelEntities.Users;
using UserAgent.UserAgentParse;

namespace MatchCut.Api.Services
{
    public sealed class AuthService : IAuthService
    {
        public async Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            var registration = new RegisterationInfo
            {
                EmailID = request.Email,
                Password = request.Password,
                ConfirmPassword = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName,
                MobileNumber = request.MobileNumber,
                IsVerified = true,
            };

            var result = await new AppUserController().RegisterUser(registration, Guid.Empty);
            if (result == null || result.UserID == Guid.Empty)
            {
                var message = result?.OutValue == 1 ? "Email already exists" : "Registration failed";
                return new AuthResult { Success = false, Message = message };
            }

            return new AuthResult
            {
                Success = true,
                UserId = result.UserID,
                Email = request.Email,
                FullName = $"{request.FirstName} {request.LastName}".Trim(),
            };
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request, string? ipAddress, string? userAgentHeader)
        {
            var device = new UserAgents(userAgentHeader ?? string.Empty).Devices;
            var loginInfo = new LoginInfo
            {
                EmailID = request.Email,
                Password = request.Password,
                LoginIP = ipAddress ?? string.Empty,
                LoginDevice = device,
                Browser = new UserAgents(device).Browser.Name,
            };

            var user = await new BAccountController().Login(loginInfo);
            if (user == null)
            {
                return new AuthResult { Success = false, Message = "Invalid email or password" };
            }
            if (!string.IsNullOrEmpty(user.Message))
            {
                return new AuthResult { Success = false, Message = user.Message };
            }

            return new AuthResult
            {
                Success = true,
                UserId = user.UserID,
                Email = user.EmailID,
                FullName = user.FullName,
                RoleName = user.RoleName,
            };
        }
    }
}
