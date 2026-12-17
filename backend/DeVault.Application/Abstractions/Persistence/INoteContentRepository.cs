using DeVault.Domain.Documents;

namespace DeVault.Application.Abstractions.Persistence
{
    public interface INoteContentRepository
    {
        Task InsertAsync(NoteContent content, CancellationToken ct = default);
        Task<NoteContent?> GetByNoteIdAsync(Guid noteId, CancellationToken ct = default);
        Task<IReadOnlyList<NoteContent>> GetByNoteIdsAsync(IEnumerable<Guid> noteIds, CancellationToken ct = default);
        Task ReplaceAsync(NoteContent content, CancellationToken ct = default);
        Task DeleteAsync(Guid noteId, CancellationToken ct = default);
    }
}
