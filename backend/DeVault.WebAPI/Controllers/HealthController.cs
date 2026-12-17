using DeVault.Application.Abstractions.Messaging;
using DeVault.Application.Features.Health.Queries.CheckDependencies;
using DeVault.Application.Features.Health.Queries.Ping;
using Microsoft.AspNetCore.Mvc;

namespace DeVault.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController(IDispatcher dispatcher) : ControllerBase
    {
        [HttpGet("ping")]
        [ProducesResponseType<PingResponse>(StatusCodes.Status200OK)]
        public async Task<ActionResult<PingResponse>> Ping([FromQuery] string? message, CancellationToken ct)
        {
            var result = await dispatcher.QueryAsync(new PingQuery(message), ct);
            return Ok(result);
        }

        [HttpGet("dependencies")]
        [ProducesResponseType<DependenciesHealthResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<DependenciesHealthResponse>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<DependenciesHealthResponse>> CheckDependencies(CancellationToken ct)
        {
            var status = await dispatcher.QueryAsync(new CheckDependenciesQuery(), ct);
            return status.IsAllHealthy ? Ok(status) : StatusCode(StatusCodes.Status503ServiceUnavailable, status);
        }
    }
}
