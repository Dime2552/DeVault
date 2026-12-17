namespace DeVault.Application.Abstractions.Diagnostics
{
    public interface IDatabaseHealthChecker
    {
        Task<DatabaseHealthStatus> CheckAsync(CancellationToken ct = default);
    }

    public sealed record DatabaseHealthStatus (bool Postgres, bool Mongo)
    {
        public bool IsAllHealthy => Postgres && Mongo;
    }
}
