using Microsoft.AspNetCore.Mvc;
using NotesMvc.Models;
using NotesMvc.Services;

namespace NotesMvc.Controllers
{
    public class NotesController : Controller
    {
        private readonly NotesApiService _service;
        public NotesController(NotesApiService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var notes = await _service.GetNotesAsync();
            return View(notes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Note note)
        {
            if (!ModelState.IsValid) return View(note);
            await _service.CreateNoteAsync(note);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _service.GetNoteAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Note note)
        {
            if (!ModelState.IsValid) return View(note);
            await _service.UpdateNoteAsync(note);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteNoteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
