using AuthProject.Features.Common.Entities;
using AuthProject.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthProject.Features.Auth.VerifyEmail
{
    public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, AuthResult>
    {
        private readonly UserManager<AppUser> _userManager;

        public VerifyEmailCommandHandler(UserManager<AppUser> userManager)  
        {
            _userManager = userManager;
        }

        public async Task<AuthResult> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Dto.Email);
            if (user == null) return new AuthResult(false, "Invalid request.");

            var result =await _userManager.ConfirmEmailAsync(user, request.Dto.Token);
            if (!result.Succeeded)
                return new AuthResult(false, result.Errors.Select(e => e.Description));

            return new AuthResult(true, "Email verified successfully.");
        }
    }
}
