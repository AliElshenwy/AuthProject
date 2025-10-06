using AuthProject.DTOs;
using AuthProject.Shared;
using MediatR;

namespace AuthProject.Features.Auth.VerifyEmail
{
    public record VerifyEmailCommand(VerifyEmailDto Dto) :IRequest<AuthResult>
    {
      
    }
    
}
