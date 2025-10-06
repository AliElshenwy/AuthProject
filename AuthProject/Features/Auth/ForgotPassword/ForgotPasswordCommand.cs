using AuthProject.DTOs;
using AuthProject.Features.Common.Entities;
using AuthProject.Shared;
using MediatR;

namespace AuthProject.Features.Auth.ForgotPassword
{
    public record ForgotPasswordCommand(ForgotPasswordDto dto) :IRequest<AuthResult>
    {
    }
}
