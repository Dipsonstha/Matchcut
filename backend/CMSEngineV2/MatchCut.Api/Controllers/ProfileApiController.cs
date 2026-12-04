using MatchCut.Api.Contracts;
using MatchCut.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MatchCut.Api.Controllers
{
    /// <summary>Every action here reads the target user from CurrentUserId (the
    /// authenticated cookie claim) - never from a route/body parameter - so there is
    /// no way for one user's request to read or modify another user's profile.</summary>
    [Route("api/profile")]
    [Authorize]
    public class ProfileApiController : ApiControllerBase
    {
        private readonly IProfileService profileService;

        public ProfileApiController(IProfileService profileService)
        {
            this.profileService = profileService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var profile = await profileService.GetProfileAsync(RequireUserId());
            return profile == null ? ApiFail("Profile not found", 404) : ApiOk(profile);
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProfileRequest request)
        {
            var result = await profileService.UpdateProfileAsync(RequireUserId(), request);
            return result.Success ? ApiOk(result.Profile) : ApiFail(result.Message ?? "Could not update profile");
        }

        // 5 MB - generous for a profile photo, small enough that Kestrel's default
        // ~28.6 MB request body limit isn't the only thing standing between this
        // endpoint and someone filling the disk with oversized uploads (there was no
        // size limit at all until this security review pass caught it).
        private const long MaxAvatarBytes = 5 * 1024 * 1024;

        [HttpPost("avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return ApiFail("No file uploaded");
            if (file.Length > MaxAvatarBytes)
                return ApiFail("File too large. Maximum size is 5 MB.");

            var result = await profileService.UpdateAvatarAsync(RequireUserId(), file);
            return result.Success ? ApiOk(result.Profile) : ApiFail(result.Message ?? "Could not update avatar");
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var result = await profileService.ChangePasswordAsync(RequireUserId(), request);
            return result.Success ? ApiOk<object?>(null) : ApiFail(result.Message ?? "Could not change password");
        }
    }
}
