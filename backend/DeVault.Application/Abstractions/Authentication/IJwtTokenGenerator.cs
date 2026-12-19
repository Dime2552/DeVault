using DeVault.Domain.Entities;

namespace DeVault.Application.Abstractions.Authentication
{
    public interface IJwtTokenGenerator
    {
        JwtTokenResult GenerateToken(User user);
    }

    public sealed record JwtTokenResult(string Token, DateTime ExpiresAtUtc);
}
