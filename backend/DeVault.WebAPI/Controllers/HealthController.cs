using DeVault.Application.Abstractions.Messaging;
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
    }
}
