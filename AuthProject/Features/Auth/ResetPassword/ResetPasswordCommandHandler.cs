using AuthProject.Features.Common.Entities;
using AuthProject.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthProject.Features.Auth.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, AuthResult>
    {
        private readonly UserManager<AppUser> _userManager;

        public ResetPasswordCommandHandler( UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<AuthResult> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Dto.Email);
            if (user == null) return new AuthResult(false, "Invalid request.");

            var result = await _userManager.ResetPasswordAsync(user, request.Dto.Token, request.Dto.NewPassword);
            if (!result.Succeeded)
                return new AuthResult(false, result.Errors.Select(e => e.Description));

            return new AuthResult(true, "Password reset successfully.");

        }
    }
}
