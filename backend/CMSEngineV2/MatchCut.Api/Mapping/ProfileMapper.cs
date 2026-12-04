using MatchCut.Api.Contracts;
using ModelEntities.Users;

namespace MatchCut.Api.Mapping
{
    public sealed class ProfileMapper : IProfileMapper
    {
        public ProfileDto ToDto(AfterUserLogin user) => new ProfileDto
        {
            Id = user.UserID,
            Email = user.EmailID,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            MobileNumber = user.MobileNumber,
            DateOfBirth = user.DOB,
            Gender = user.Gender,
            RoleName = user.RoleName,
            // Stored as \media\avatars\... (Windows path separators, matching the
            // existing upload convention elsewhere in the solution) - normalize to
            // forward slashes for a web-servable URL, same fix TravelSiteController's
            // Img() helper already applied for the same reason.
            AvatarUrl = string.IsNullOrWhiteSpace(user.MediumPhoto)
                ? (string.IsNullOrWhiteSpace(user.SmallPhoto) ? null : user.SmallPhoto.Replace('\\', '/'))
                : user.MediumPhoto.Replace('\\', '/'),
        };
    }
}
