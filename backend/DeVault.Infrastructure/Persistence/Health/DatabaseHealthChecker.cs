using DeVault.Application.Abstractions.Diagnostics;
using DeVault.Infrastructure.Persistence.Postgres;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DeVault.Infrastructure.Persistence.Health
{
    internal sealed class DatabaseHealthChecker(
        DeVaultDbContext dbContext,
        IMongoDatabase mongoDatabase,
        ILogger<DatabaseHealthChecker> logger) : IDatabaseHealthChecker
    {
        public async Task<DatabaseHealthStatus> CheckAsync(CancellationToken ct = default)
        {
            var postgresStatus = await CheckPostgresAsync(ct);
            var mongoDbStatus = await CheckMongoDbAsync(ct);

            return new DatabaseHealthStatus(postgresStatus, mongoDbStatus);
        }

        private async Task<bool> CheckPostgresAsync(CancellationToken ct)
        {
            try
            {
                return await dbContext.Database.CanConnectAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "PostgreSQL health check failed.");
                return false;
            }
        }

        private async Task<bool> CheckMongoDbAsync(CancellationToken ct)
        {
            try
            {
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(3));

                await mongoDatabase.RunCommandAsync<BsonDocument>(
                    new BsonDocument("ping", 1),
                    cancellationToken: timeoutCts.Token);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "MongoDb health check failed.");
                return false;
            }
        }
    }
}
