using DeVault.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;

namespace DeVault.Application.Features.Health.Queries.Ping
{
    public sealed class PingQueryHandler(ILogger<PingQueryHandler> logger) : IQueryHandler<PingQuery, PingResponse>
    {
        public Task<PingResponse> HandleAsync(PingQuery query, CancellationToken ct = default)
        {
            var echo = string.IsNullOrWhiteSpace(query.Message) ? "pong" : query.Message.Trim();

            logger.LogInformation("PingQuery executed with message: {Echo}", echo);

            var response = new PingResponse(
                Status: "healthy",
                Echo: echo,
                UtcTime: DateTime.UtcNow);

            return Task.FromResult(response);
        }
    }
}
