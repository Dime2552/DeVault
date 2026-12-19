using DeVault.Application.Abstractions.Messaging;
using DeVault.Domain.Primitives;

namespace DeVault.Application.Features.Auth.Commands.Login
{
    public sealed record LoginCommand(
        string Email,
        string Password) : ICommand<Result<AuthResponse>>;
}
