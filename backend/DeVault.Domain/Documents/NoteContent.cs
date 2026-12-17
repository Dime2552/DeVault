namespace DeVault.Domain.Documents
{
    public sealed class NoteContent
    {
        private NoteContent() { }

        public Guid NoteId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string ErrorText { get; private set; } = string.Empty;
        public string Language { get; private set; } = string.Empty;

        public Dictionary<string, string> Environment { get; private set; } = [];
        public List<FailedAttempt> FailedAttempts { get; private set; } = [];
        public List<SolutionItem> Solutions { get; private set; } = [];
        public List<NoteRevision> Revisions { get; private set; } = [];

        public static NoteContent Create(
            Guid noteId,
            string title,
            string errorText,
            string language,
            Dictionary<string, string>? environment = null,
            IEnumerable<FailedAttempt>? failedAttempts = null,
            IEnumerable<SolutionItem>? solutions = null)
        {
            if (noteId == Guid.Empty)
                throw new ArgumentException("NoteId cannot be empty", nameof(noteId));

            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(errorText);
            ArgumentException.ThrowIfNullOrWhiteSpace(language);

            return new NoteContent
            {
                NoteId = noteId,
                Title = title.Trim(),
                ErrorText = errorText.Trim(),
                Language = language.Trim().ToLowerInvariant(),
                Environment = environment is not null ? new(environment) : [],
                FailedAttempts = failedAttempts is not null ? [.. failedAttempts] : [],
                Solutions = solutions is not null ? [.. solutions] : [],
            };
        }

        public void UpdateContent(
            string title,
            string errorText,
            string language,
            Dictionary<string, string>? environment = null,
            IEnumerable<FailedAttempt>? failedAttempts = null,
            IEnumerable<SolutionItem>? solutions = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(errorText);
            ArgumentException.ThrowIfNullOrWhiteSpace(language);

            var snapshot = new NoteRevision(
                Version: Revisions.Count + 1,
                Title: Title,
                ErrorText: ErrorText,
                Solutions: [.. Solutions],
                EditedAtUtc: DateTime.UtcNow);

            Revisions.Add(snapshot);

            Title = title.Trim();
            ErrorText = errorText.Trim();
            Language = language.Trim().ToLowerInvariant();
            Environment = environment is not null ? new(environment) : [];
            FailedAttempts = failedAttempts is not null ? [.. failedAttempts] : [];
            Solutions = solutions is not null ? [.. solutions] : [];
        }
    }
}
