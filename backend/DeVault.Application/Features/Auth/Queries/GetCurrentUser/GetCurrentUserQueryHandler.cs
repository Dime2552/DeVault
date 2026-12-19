using DeVault.Application.Abstractions.Authentication;
using DeVault.Application.Abstractions.Messaging;
using DeVault.Application.Abstractions.Persistence;
using DeVault.Domain.Primitives;

namespace DeVault.Application.Features.Auth.Queries.GetCurrentUser
{
    public sealed class GetCurrentUserQueryHandler(
        ICurrentUserService currentUserService,
        IUserRepository userRepository) : IQueryHandler<GetCurrentUserQuery, Result<CurrentUserResponse>>
    {
        public async Task<Result<CurrentUserResponse>> HandleAsync(GetCurrentUserQuery query, CancellationToken ct = default)
        {
            if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
            {
                return Result.Failure<CurrentUserResponse>(Error.Unauthorized("Auth.Unauthorized", "User is not authenticated."));
            }

            var user = await userRepository.GetByIdAsync(currentUserService.UserId.Value, ct);

            if (user is null)
            {
                return Result.Failure<CurrentUserResponse>(Error.NotFound("Auth.UserNotFound", "User account no longer exists."));
            }

            return new CurrentUserResponse(user.Id, user.Username, user.Email, user.CreatedAt);
        }
    }
}
