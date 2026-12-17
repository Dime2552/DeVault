namespace DeVault.Domain.Documents
{
    public sealed record NoteRevision(
        int Version,
        string Title,
        string ErrorText,
        List<SolutionItem> Solutions,
        DateTime EditedAtUtc
    );
}
