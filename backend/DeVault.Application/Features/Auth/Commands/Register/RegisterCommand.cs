using DeVault.Application.Abstractions.Messaging;
using DeVault.Domain.Primitives;

namespace DeVault.Application.Features.Auth.Commands.Register
{
    public sealed record RegisterCommand(
        string Username,
        string Email,
        string Password) : ICommand<Result<AuthResponse>>;
}
