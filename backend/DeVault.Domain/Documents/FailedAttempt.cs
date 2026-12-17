namespace DeVault.Domain.Documents
{
    public sealed record FailedAttempt(
        string Description,
        string? WhyItFailed
    );
}
