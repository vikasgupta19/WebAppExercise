using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using NotesMvc.Models;

namespace NotesMvc.Services
{
    public class NotesApiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "http://localhost:5251/api/notes"; // Update if needed

        public NotesApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Note>> GetNotesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Note>>(ApiBaseUrl);
        }

        public async Task<Note> GetNoteAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Note>($"{ApiBaseUrl}/{id}");
        }

        public async Task CreateNoteAsync(Note note)
        {
            await _httpClient.PostAsJsonAsync(ApiBaseUrl, note);
        }

        public async Task UpdateNoteAsync(Note note)
        {
            await _httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{note.Id}", note);
        }

        public async Task DeleteNoteAsync(int id)
        {
            await _httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
        }
    }
}
