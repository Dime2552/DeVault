namespace DeVault.Domain.Documents
{
    public sealed record SolutionItem(
        string Summary,
        string? Code,
        string? Language
    );
}
