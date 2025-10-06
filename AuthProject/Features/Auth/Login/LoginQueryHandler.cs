using AuthProject.DTOs;
using AuthProject.Features.Common.Entities;
using AuthProject.Features.Common.Interfaces;
using AuthProject.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthProject.Features.Auth.Login
{
    public class LoginQueryHandler : IRequestHandler<LoginQuery, AuthResult>
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IJwtService _jwtService;

        public LoginQueryHandler(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager ,IJwtService jwtService )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
        }
        public async Task<AuthResult> Handle(LoginQuery request, CancellationToken cancellationToken)
        {
            var User = await _userManager.FindByEmailAsync(request.Dto.Email);
            if (User == null )
            {
                return new AuthResult
                {
                    Errors = new[] { "User does not exist" },
                    Success = false
                };
            }
            var result = await _signInManager.CheckPasswordSignInAsync(User, request.Dto.Password, false);
            if (!result.Succeeded)
            {
                return new AuthResult
                {
                    Errors = new[] { "Invalid Credentials" },
                    Success = false
                };
            }
            //if (!User.EmailConfirmed)
            //{
            //    return new AuthResult
            //    {
            //        Errors = new[] { "Email not confirmed" },
            //        Success = false
            //    };
            //}
            var token = _jwtService.GenerateJWTToken(User);
            return new AuthResult
            {
                Success = true,
                Token = token
            };

        }
    }
}
