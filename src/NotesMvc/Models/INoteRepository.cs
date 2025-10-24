using System.Threading.Tasks;

namespace NotesMvc.Models
{
    public interface INoteRepository
    {
        Task<List<Note>> GetAllAsync();
        Task<Note?> GetAsync(int id);
        Task CreateAsync(Note note);
        Task UpdateAsync(int id, Note note);
        Task<bool> DeleteAsync(int id);
        Task<int> NextIdAsync();
    }
}
