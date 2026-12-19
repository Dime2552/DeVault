using DeVault.Application.Abstractions.Authentication;
using DeVault.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace DeVault.Infrastructure.Authentication
{
    internal sealed class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<User> _hasher = new();

        public string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool Verify(string password, string passwordHash)
        {
            var result = _hasher.VerifyHashedPassword(null!, passwordHash, password);
            return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
