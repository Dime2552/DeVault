using DeVault.Application.Abstractions.Persistence;
using DeVault.Domain.Documents;
using MongoDB.Driver;

namespace DeVault.Infrastructure.Persistence.Mongo.Repositories
{
    internal sealed class NoteContentRepository(IMongoDatabase database) : INoteContentRepository
    {
        private readonly IMongoCollection<NoteContent> _collection = database.GetCollection<NoteContent>("note_contents");

        public async Task DeleteAsync(Guid noteId, CancellationToken ct = default)
        {
            await _collection.DeleteOneAsync(x => x.NoteId == noteId, ct);
        }

        public async Task<NoteContent?> GetByNoteIdAsync(Guid noteId, CancellationToken ct = default)
        {
            return await _collection.Find(x => x.NoteId == noteId).FirstOrDefaultAsync(ct);
        }

        public async Task<IReadOnlyList<NoteContent>> GetByNoteIdsAsync(IEnumerable<Guid> noteIds, CancellationToken ct = default)
        {
            var ids = noteIds.Distinct().ToList();
            if (ids.Count == 0) return [];

            var filter = Builders<NoteContent>.Filter.In(x => x.NoteId, ids);
            return await _collection.Find(filter).ToListAsync(ct);
        }

        public async Task InsertAsync(NoteContent content, CancellationToken ct = default)
        {
            await _collection.InsertOneAsync(content, cancellationToken: ct);
        }

        public async Task ReplaceAsync(NoteContent content, CancellationToken ct = default)
        {
            await _collection.ReplaceOneAsync(x => x.NoteId == content.NoteId, content, cancellationToken: ct);
        }
    }
}
