using AuthProject.Features.Common.Entities;

namespace AuthProject.Features.Common.Interfaces
{
    public interface IJwtService
    {
        public string GenerateJWTToken(AppUser user);
    }
}
