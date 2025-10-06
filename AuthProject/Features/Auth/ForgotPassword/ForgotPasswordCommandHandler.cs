using AuthProject.Features.Common.Entities;
using AuthProject.Features.Common.Interfaces;
using AuthProject.Shared;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace AuthProject.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, AuthResult>
    {
        private readonly UserManager<AppUser> _userManager;

   

        public ForgotPasswordCommandHandler(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        
            
        }
        public async Task<AuthResult> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
          var user = await _userManager.FindByEmailAsync(request.dto.Email!);
            if (user == null)
            {
                return new AuthResult(true, "If the email exists, reset link has been sent.");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return new AuthResult(true,token);
        }
    }
}
