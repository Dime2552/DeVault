namespace DeVault.Domain.Entities
{
    public sealed class Tag
    {
        private Tag() { }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;

        public ICollection<NoteTag> NoteTags { get; private set; } = [];

        public static Tag Create(string name, string slug)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentException.ThrowIfNullOrWhiteSpace(slug);

            return new Tag
            {
                Id = Guid.CreateVersion7(),
                Name = name.Trim(),
                Slug = slug.Trim().ToLowerInvariant()
            };
        }
    }
}
