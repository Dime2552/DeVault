using DeVault.Application.Abstractions.Authentication;
using DeVault.Application.Abstractions.Diagnostics;
using DeVault.Application.Abstractions.Persistence;
using DeVault.Infrastructure.Authentication;
using DeVault.Infrastructure.Persistence.Health;
using DeVault.Infrastructure.Persistence.Mongo;
using DeVault.Infrastructure.Persistence.Mongo.Repositories;
using DeVault.Infrastructure.Persistence.Postgres;
using DeVault.Infrastructure.Persistence.Postgres.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace DeVault.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddPostgres(services, configuration);
            AddMongoDb(services, configuration);
            AddAuthenticationServices(services, configuration);

            services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();

            return services;
        }

        private static void AddPostgres(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Postgres")
                ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

            services.AddDbContext<DeVaultDbContext>(options => options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        private static void AddMongoDb(IServiceCollection services, IConfiguration configuration)
        {
            var mongoSettings = configuration
                .GetSection(MongoDbSettings.SectionName)
                .Get<MongoDbSettings>();

            if (mongoSettings is null
                || string.IsNullOrWhiteSpace(mongoSettings.ConnectionString)
                || string.IsNullOrWhiteSpace(mongoSettings.DatabaseName))
            {
                throw new InvalidOperationException("MongoDB settings are missing or incomplete.");
            }

            MongoDbConfiguration.Configure();

            services.AddSingleton(mongoSettings);
            services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoSettings.ConnectionString));
            services.AddScoped<IMongoDatabase>(sp =>
                sp.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.DatabaseName));

            services.AddScoped<INoteContentRepository, NoteContentRepository>();
        }

        private static void AddAuthenticationServices(IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration
                .GetSection(JwtSettings.SectionName)
                .Get<JwtSettings>();

            if (jwtSettings is null 
                || string.IsNullOrWhiteSpace(jwtSettings.Issuer)
                || string.IsNullOrWhiteSpace(jwtSettings.Audience)
                || string.IsNullOrWhiteSpace(jwtSettings.SecretKey)
                || jwtSettings.SecretKey.Length < 32)
            {
                throw new InvalidOperationException("JWT settings are missing or SecretKey is shorter than 32 characters.");
            }

            services.AddSingleton(jwtSettings);
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        }
    }
}
