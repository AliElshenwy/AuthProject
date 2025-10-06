using AuthProject.DTOs;
using AuthProject.Shared;
using MediatR;

namespace AuthProject.Features.Auth.Login
{
    public record LoginQuery (LoginDto Dto):IRequest<AuthResult>
    {
    }
}
