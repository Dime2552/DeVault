using DeVault.Application.Abstractions.Authentication;
using DeVault.Domain.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DeVault.Infrastructure.Authentication
{
    internal sealed class JwtTokenGenerator(JwtSettings jwtSettings) : IJwtTokenGenerator
    {
        public JwtTokenResult GenerateToken(User user)
        {
            var now = DateTime.UtcNow;
            var expiresAt = now.AddMinutes(jwtSettings.ExpirationMinutes);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.Email] = user.Email,
                [JwtRegisteredClaimNames.UniqueName] = user.Username,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            };

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtSettings.Issuer,
                Audience = jwtSettings.Audience,
                Claims = claims,
                IssuedAt = now,
                NotBefore = now,
                Expires = expiresAt,
                SigningCredentials = credentials
            };

            var handler = new JsonWebTokenHandler();
            var token = handler.CreateToken(descriptor);

            return new JwtTokenResult(token, expiresAt);
        }
    }
}
