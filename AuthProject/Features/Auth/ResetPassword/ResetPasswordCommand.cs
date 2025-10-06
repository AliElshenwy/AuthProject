using AuthProject.DTOs;
using AuthProject.Shared;
using MediatR;

namespace AuthProject.Features.Auth.ResetPassword
{
    public record ResetPasswordCommand(ResetPasswordDto Dto) : IRequest<AuthResult>
    {
    }
}
