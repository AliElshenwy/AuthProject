using Microsoft.AspNetCore.Identity;

namespace AuthProject.Features.Common.Entities
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string? PasswordResetToken { get; set; } = string.Empty;
        public DateTime? PasswordResetTokenExpiry { get; set; } = DateTime.UtcNow;

    }
}
