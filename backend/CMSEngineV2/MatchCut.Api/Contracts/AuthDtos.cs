using System.ComponentModel.DataAnnotations;

namespace MatchCut.Api.Contracts
{
    public class RegisterRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Matches ModelEntities/Users/RegisterationInfo.cs's existing
        // [StringLength(100, MinimumLength = 8)] exactly - not inventing a
        // different password policy for consumer registration than the CMS's
        // own registration model already enforces.
        [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        public string MobileNumber { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class UserProfileDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? RoleName { get; set; }
    }
}
