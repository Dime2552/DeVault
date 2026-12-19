using DeVault.Application.Abstractions.Messaging;
using DeVault.Application.Features.Auth;
using DeVault.Application.Features.Auth.Commands.Login;
using DeVault.Application.Features.Auth.Commands.Register;
using DeVault.Application.Features.Auth.Queries.GetCurrentUser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeVault.WebAPI.Controllers
{
    [Route("api/[controller]")]
    public class AuthController(IDispatcher dispatcher) : ApiControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterCommand command, CancellationToken ct)
        {
            var result = await dispatcher.SendAsync(command, ct);
            return HandleResult(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginCommand command, CancellationToken ct)
        {
            var result = await dispatcher.SendAsync(command, ct);
            return HandleResult(result);
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<CurrentUserResponse>> Me(CancellationToken ct)
        {
            var result = await dispatcher.QueryAsync(new GetCurrentUserQuery(), ct);
            return HandleResult(result);
        }
    }
}
