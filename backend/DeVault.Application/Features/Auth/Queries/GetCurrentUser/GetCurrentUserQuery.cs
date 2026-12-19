using DeVault.Application.Abstractions.Messaging;
using DeVault.Domain.Primitives;

namespace DeVault.Application.Features.Auth.Queries.GetCurrentUser
{
    public sealed record GetCurrentUserQuery : IQuery<Result<CurrentUserResponse>>;

    public sealed record CurrentUserResponse(
        Guid UserId,
        string Username,
        string Email,
        DateTime CreatedAt);
}
