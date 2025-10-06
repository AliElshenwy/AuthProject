using AuthProject.Features.Auth.ForgotPassword;
using AuthProject.Features.Auth.Login;
using AuthProject.Features.Auth.Register;
using AuthProject.Features.Auth.ResetPassword;
using AuthProject.Features.Auth.VerifyEmail;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController( IMediator mediator)
        {
            _mediator = mediator;
        }
        
        [HttpPost("register")]
        public async Task<IActionResult> Register( RegisterCommand command) => Ok(await _mediator.Send(command));

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginQuery query) => Ok(await _mediator.Send(query));

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command) => Ok(await _mediator.Send(command));

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
            => Ok(await _mediator.Send(command));

        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromQuery] VerifyEmailCommand command)
            => Ok(await _mediator.Send(command));
    }
}
