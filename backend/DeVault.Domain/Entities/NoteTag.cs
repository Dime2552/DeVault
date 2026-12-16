namespace DeVault.Domain.Entities
{
    public sealed class NoteTag
    {
        private NoteTag() { }

        public Guid NoteId { get; private set; }
        public Guid TagId { get; private set; }

        public Note Note { get; private set; } = null!;
        public Tag Tag { get; private set; } = null!;

        public static NoteTag Create(Guid noteId, Guid tagId)
        {
            if (noteId == Guid.Empty)
                throw new ArgumentException("NoteId cannot be empty.", nameof(noteId));
            if (tagId == Guid.Empty)
                throw new ArgumentException("TagId cannot be empty.", nameof(tagId));

            return new NoteTag {
                NoteId = noteId,
                TagId = tagId
            };
        }
    }
}
