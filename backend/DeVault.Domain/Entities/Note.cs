namespace DeVault.Domain.Entities
{
    public sealed class Note
    {
        private Note() { }

        public Guid Id { get; private set; }
        public Guid AuthorId { get; private set; }
        public bool IsPublic { get; private set; } = false;
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public User Author { get; private set; } = null!;
        public ICollection<NoteTag> NoteTags { get; private set; } = [];

        public static Note CreatePrivate(Guid authorId)
        {
            if (authorId == Guid.Empty)
                throw new ArgumentException("AuthorId cannot be empty.", nameof(authorId));

            var now = DateTime.UtcNow;

            return new Note
            {
                Id = Guid.CreateVersion7(),
                AuthorId = authorId,
                IsPublic = false,
                CreatedAt = now,
                UpdatedAt = now,
            };
        }

        public void MakePublic()
        {
            if (IsPublic) return;
            IsPublic = true;
            MarkUpdated();
        }

        public void MakePrivate()
        {
            if (!IsPublic) return;
            IsPublic = false;
            MarkUpdated();
        }

        public void MarkUpdated()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
