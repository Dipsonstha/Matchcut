using MatchCut.Api.Contracts;

namespace MatchCut.Api.Services
{
    public class ProfileResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public ProfileDto? Profile { get; set; }

        public static ProfileResult Ok(ProfileDto profile) => new ProfileResult { Success = true, Profile = profile };
        public static ProfileResult Fail(string message) => new ProfileResult { Success = false, Message = message };
    }

    /// <summary>Wraps the existing LogicLayes.BusinessController.AppUserController
    /// (GetUserByUserID / UpdateUserProfile / CheckPassword / UpdateUserPhoto) -
    /// no user-write logic is reimplemented here, only orchestrated for the API.</summary>
    public interface IProfileService
    {
        Task<ProfileDto?> GetProfileAsync(Guid userId);
        Task<ProfileResult> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
        Task<ProfileResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
        Task<ProfileResult> UpdateAvatarAsync(Guid userId, IFormFile file);
    }
}
