using DeVault.Application.Abstractions.Diagnostics;
using DeVault.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;

namespace DeVault.Application.Features.Health.Queries.CheckDependencies
{
    public sealed class CheckDependenciesQueryHandler(
        IDatabaseHealthChecker databaseHealthChecker,
        ILogger<CheckDependenciesQueryHandler> logger) : IQueryHandler<CheckDependenciesQuery, DependenciesHealthResponse>
    {
        public async Task<DependenciesHealthResponse> HandleAsync(CheckDependenciesQuery query, CancellationToken ct = default)
        {
            var status = await databaseHealthChecker.CheckAsync(ct);

            if (!status.IsAllHealthy)
            {
                logger.LogWarning(
                    "Dependency health check degraded. Postgres: {Postgres}, MongoDB: {MongoDb}",
                    status.Postgres,
                    status.Mongo);
            }

            return new DependenciesHealthResponse(
                IsAllHealthy: status.IsAllHealthy,
                Postgres: status.Postgres,
                MongoDb: status.Mongo,
                UtcTime: DateTime.UtcNow);
        }
    }
}
