using DeVault.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeVault.Infrastructure.Persistence.Postgres
{
    public sealed class DeVaultDbContext(DbContextOptions<DeVaultDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<NoteTag> NoteTags => Set<NoteTag>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeVaultDbContext).Assembly);
        }
    }
}
