using DeVault.Application.Abstractions.Messaging;

namespace DeVault.Application.Features.Health.Queries.Ping
{
    public sealed record PingQuery(string? Message) : IQuery<PingResponse>;

    public sealed record PingResponse(string Status, string Echo, DateTime UtcTime);
}
