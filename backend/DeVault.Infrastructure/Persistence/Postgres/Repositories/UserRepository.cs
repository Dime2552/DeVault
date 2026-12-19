using DeVault.Application.Abstractions.Persistence;
using DeVault.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeVault.Infrastructure.Persistence.Postgres.Repositories
{
    internal sealed class UserRepository(DeVaultDbContext dbContext) : IUserRepository
    {
        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await dbContext.Users.AddAsync(user, ct);
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, ct);
        }

        public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        {
            var normalizedUsername = username.Trim().ToLowerInvariant();
            return await dbContext.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername, ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
        }
    }
}
