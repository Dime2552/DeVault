using DeVault.Application.Abstractions.Persistence;

namespace DeVault.Infrastructure.Persistence.Postgres
{
    internal sealed class UnitOfWork(DeVaultDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return dbContext.SaveChangesAsync(ct);
        }
    }
}
