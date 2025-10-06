using AuthProject.Features.Common.Entities;
using AuthProject.Features.Common.Interfaces;
using AuthProject.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthProject.Features.Auth.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResult>
    {
        
        private readonly UserManager<AppUser> _userManager;

        public RegisterCommandHandler(UserManager<AppUser> userManager )
        {
       
            _userManager = userManager;
        }
        public async Task<AuthResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = new AppUser
            {
                UserName = request.dto.Email,
                Email = request.dto.Email,
                FirstName = request.dto.FirstName,
                EmailConfirmed=true
            };
            var result =await _userManager.CreateAsync(user, request.dto.Password);
            if (!result.Succeeded) 
            {
                return new AuthResult(false, result.Errors.Select(e => e.Description));
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            return new AuthResult(true, "User created successfully. Please check your email to verify your account.");
        }
    }
}
