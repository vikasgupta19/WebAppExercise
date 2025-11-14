using NotesApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NotesApi.Persistent
{
    public interface INotesRepository
    {
        Task<IEnumerable<Note>> GetAllAsync();
        Task<Note?> GetByIdAsync(int id);
        Task AddAsync(Note note);
        Task UpdateAsync(Note note);
        Task DeleteAsync(int id);
    }
}
