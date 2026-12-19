using DeVault.Application.Abstractions.Authentication;
using DeVault.Application.Abstractions.Messaging;
using DeVault.Application.Abstractions.Persistence;
using DeVault.Domain.Entities;
using DeVault.Domain.Primitives;
using Microsoft.Extensions.Logging;

namespace DeVault.Application.Features.Auth.Commands.Register
{
    public sealed class RegisterCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<RegisterCommandHandler> logger) : ICommandHandler<RegisterCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> HandleAsync(RegisterCommand command, CancellationToken ct = default)
        {
            var normalizedEmail = command.Email.Trim().ToLowerInvariant();
            var normalizedUsername = command.Username.Trim();

            if (await userRepository.ExistsByEmailAsync(normalizedEmail, ct))
                return Result.Failure<AuthResponse>(Error.Conflict("Auth.DuplicateEmail", "An account with this email already exists."));

            if (await userRepository.ExistsByUsernameAsync(normalizedUsername, ct))
                return Result.Failure<AuthResponse>(Error.Conflict("Auth.DuplicateUsername", "This username is already taken."));

            var passwordHash = passwordHasher.Hash(command.Password);
            var user = User.Create(normalizedUsername, normalizedEmail, passwordHash);

            await userRepository.AddAsync(user, ct);
            await unitOfWork.SaveChangesAsync(ct);

            var jwt = jwtTokenGenerator.GenerateToken(user);

            logger.LogInformation("New user registered: {UserId}", user.Id);

            return new AuthResponse(user.Id, user.Username, user.Email, jwt.Token, jwt.ExpiresAtUtc);
        }
    }
}
