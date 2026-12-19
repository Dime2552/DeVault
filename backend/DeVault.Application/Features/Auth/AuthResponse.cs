namespace DeVault.Application.Features.Auth
{
    public sealed record AuthResponse(
        Guid UserId,
        string Username,
        string Email,
        string Token,
        DateTime ExpiresAtUtc);
}
