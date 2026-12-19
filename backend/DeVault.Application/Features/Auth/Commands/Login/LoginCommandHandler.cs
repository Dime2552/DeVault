using DeVault.Application.Abstractions.Authentication;
using DeVault.Application.Abstractions.Messaging;
using DeVault.Application.Abstractions.Persistence;
using DeVault.Domain.Primitives;
using Microsoft.Extensions.Logging;

namespace DeVault.Application.Features.Auth.Commands.Login
{
    public sealed class LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<LoginCommandHandler> logger) : ICommandHandler<LoginCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> HandleAsync(LoginCommand command, CancellationToken ct = default)
        {
            var normalizedEmail = command.Email.Trim().ToLowerInvariant();
            var user = await userRepository.GetByEmailAsync(normalizedEmail, ct);
            
            if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
            {
                logger.LogWarning("Failed login attempt for email: {Email}", normalizedEmail);

                return Result.Failure<AuthResponse>(
                    Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password."));
            }

            var jwt = jwtTokenGenerator.GenerateToken(user);

            logger.LogInformation("User logged in: {UserId}", user.Id);

            return new AuthResponse(user.Id, user.Username, user.Email, jwt.Token, jwt.ExpiresAtUtc);
        }
    }
}
