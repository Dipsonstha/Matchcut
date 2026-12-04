using LogicLayes.BusinessController;
using MatchCut.Api.Contracts;
using MatchCut.Api.Mapping;
using ModelEntities.Users;

namespace MatchCut.Api.Services
{
    public sealed class ProfileService : IProfileService
    {
        private readonly IProfileMapper mapper;
        private readonly IAvatarStorage avatarStorage;

        public ProfileService(IProfileMapper mapper, IAvatarStorage avatarStorage)
        {
            this.mapper = mapper;
            this.avatarStorage = avatarStorage;
        }

        public async Task<ProfileDto?> GetProfileAsync(Guid userId)
        {
            var user = await new AppUserController().GetUserByUserID(userId);
            return user == null || user.UserID == Guid.Empty ? null : mapper.ToDto(user);
        }

        public async Task<ProfileResult> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
        {
            var current = await new AppUserController().GetUserByUserID(userId);
            if (current == null || current.UserID == Guid.Empty)
                return ProfileResult.Fail("User not found");

            var editProfile = new EditProfileInfo
            {
                UserID = userId,
                // RoleID is not on UpdateProfileRequest at all - a consumer can never
                // supply it, and it's explicitly carried forward from the user's
                // current role here. usp_AppUser_Update unconditionally overwrites
                // AppUserInRole.RoleID with whatever is passed - omitting this line
                // would silently reset every user's role to 0 on their first profile
                // edit. Found by reading the stored proc directly, not assumed.
                RoleID = current.RoleID,
                EmailID = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                MobileNumber = request.MobileNumber,
                DOB = request.DateOfBirth,
                Gender = request.Gender,
            };

            var result = await new AppUserController().UpdateUserProfile(editProfile, userId);
            if (result == null || !result.Success)
                return ProfileResult.Fail(result?.Message ?? "Could not update profile");

            var updated = await GetProfileAsync(userId);
            return updated == null ? ProfileResult.Fail("Could not update profile") : ProfileResult.Ok(updated);
        }

        public async Task<ProfileResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
        {
            var passwordManager = new PasswordManager
            {
                // UserID is inherited from CommonInfo and is NOT set internally by
                // CheckPassword/SaveNewPassword despite objUserId also being passed
                // as a separate parameter - confirmed by reading AccountController.cs's
                // own ChangePassword action, which sets this explicitly before calling
                // CheckPassword. Omitting it means usp_AppUser_UpdatePassword runs with
                // UserID = Guid.Empty, matches zero rows, and still returns Success=1
                // (no @@ROWCOUNT check) - a silent no-op, caught by live-testing this
                // exact scenario (old password kept working, new one didn't).
                UserID = userId,
                Password = request.CurrentPassword,
                NewPassword = request.NewPassword,
                ConfirmPassword = request.ConfirmPassword,
            };

            var result = await new AppUserController().CheckPassword(userId, passwordManager);
            if (result == null || !result.Success)
                return ProfileResult.Fail(result?.Message ?? "Could not change password");

            return ProfileResult.Ok(await GetProfileAsync(userId) ?? new ProfileDto { Id = userId });
        }

        public async Task<ProfileResult> UpdateAvatarAsync(Guid userId, IFormFile file)
        {
            var savedPath = await avatarStorage.SaveAsync(userId, file);
            if (savedPath == null)
                return ProfileResult.Fail("Unsupported file type. Use PNG, JPG, GIF, or WEBP.");

            var saved = await new AppUserController().UpdateUserPhoto(userId, savedPath, savedPath);
            if (!saved)
                return ProfileResult.Fail("Could not save avatar");

            var updated = await GetProfileAsync(userId);
            return updated == null ? ProfileResult.Fail("Could not save avatar") : ProfileResult.Ok(updated);
        }
    }
}
