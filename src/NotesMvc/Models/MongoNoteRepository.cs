using MongoDB.Driver;

namespace NotesMvc.Models
{
    public class MongoNoteRepository : INoteRepository
    {
        private readonly IMongoCollection<Note> _col;
        public MongoNoteRepository(IMongoDatabase db)
        {
            _col = db.GetCollection<Note>("Notes");
        }

        public async Task<List<Note>> GetAllAsync()
            => await _col.Find(_ => true).SortByDescending(x => x.IsPinned).ThenBy(x => x.Id).ToListAsync();

        public async Task<Note?> GetAsync(int id)
            => await _col.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<int> NextIdAsync()
        {
            var last = await _col.Find(_ => true).Project(x => x.Id).SortByDescending(x => x).FirstOrDefaultAsync();
            return last + 1;
        }

        public async Task CreateAsync(Note note) => await _col.InsertOneAsync(note);

        public async Task UpdateAsync(int id, Note note)
        {
            var existing = await GetAsync(id);
            if (existing == null) return;
            note.Id = id;
            note._id = existing._id;
            await _col.ReplaceOneAsync(x => x.Id == id, note);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var res = await _col.DeleteOneAsync(x => x.Id == id);
            return res.DeletedCount > 0;
        }
    }
}
