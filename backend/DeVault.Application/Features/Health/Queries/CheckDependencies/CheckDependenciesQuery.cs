using DeVault.Application.Abstractions.Messaging;

namespace DeVault.Application.Features.Health.Queries.CheckDependencies
{
    public sealed record CheckDependenciesQuery : IQuery<DependenciesHealthResponse>;
    public sealed record DependenciesHealthResponse(
        bool IsAllHealthy,
        bool Postgres,
        bool MongoDb,
        DateTime UtcTime);
}
