using AuthProject.DTOs;
using AuthProject.Shared;
using MediatR;

namespace AuthProject.Features.Auth.Register
{
    public record RegisterCommand(RegisterDto dto) : IRequest<AuthResult>
    {

    }  
}
