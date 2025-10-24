using Microsoft.AspNetCore.Mvc;
using NotesMvc.Models;

namespace NotesMvc.Controllers
{
    public class NotesController : Controller
    {
        private readonly INoteRepository _repo;
        public NotesController(INoteRepository repo) { _repo = repo; }

        // GET /Notes
        public async Task<IActionResult> Index(string search, string category, NotePriority? priority, bool? pinned)
        {
            var notes = await _repo.GetAllAsync();
            
            // Apply filters
            if (!string.IsNullOrEmpty(search))
                notes = notes.Where(n => n.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                        n.Content.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            
            if (!string.IsNullOrEmpty(category))
                notes = notes.Where(n => n.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
            
            if (priority.HasValue)
                notes = notes.Where(n => n.Priority == priority.Value).ToList();
            
            if (pinned.HasValue)
                notes = notes.Where(n => n.IsPinned == pinned.Value).ToList();
            
            // Sort: pinned first, then by priority, then by updated date
            notes = notes.OrderByDescending(n => n.IsPinned)
                        .ThenByDescending(n => n.Priority)
                        .ThenByDescending(n => n.UpdatedAt)
                        .ToList();
            
            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Priority = priority;
            ViewBag.Pinned = pinned;
            ViewBag.Categories = notes.Select(n => n.Category).Distinct().OrderBy(c => c).ToList();
            
            return View(notes);
        }

        // GET /Notes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var note = await _repo.GetAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // GET /Notes/Create
        public IActionResult Create() => View(new Note());

        // POST /Notes/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note, string tagsInput)
        {
            if (!ModelState.IsValid) return View(note);
            
            if (note.Id == 0) note.Id = await _repo.NextIdAsync();
            note.CreatedAt = DateTime.UtcNow;
            note.UpdatedAt = DateTime.UtcNow;
            
            // Parse tags
            if (!string.IsNullOrEmpty(tagsInput))
                note.Tags = tagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                   .Select(t => t.Trim()).ToList();
            
            await _repo.CreateAsync(note);
            TempData["Success"] = "Note created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Notes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _repo.GetAsync(id);
            if (note == null) return NotFound();
            ViewBag.TagsInput = string.Join(", ", note.Tags);
            return View(note);
        }

        // POST /Notes/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Note note, string tagsInput)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TagsInput = tagsInput;
                return View(note);
            }
            
            note.Id = id;
            note.UpdatedAt = DateTime.UtcNow;
            
            // Parse tags
            if (!string.IsNullOrEmpty(tagsInput))
                note.Tags = tagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                   .Select(t => t.Trim()).ToList();
            else
                note.Tags = new List<string>();
            
            await _repo.UpdateAsync(id, note);
            TempData["Success"] = "Note updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET /Notes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _repo.GetAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        // POST /Notes/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            TempData["Success"] = "Note deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
        
        // POST /Notes/TogglePin/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePin(int id)
        {
            var note = await _repo.GetAsync(id);
            if (note == null) return NotFound();
            
            note.IsPinned = !note.IsPinned;
            note.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(id, note);
            
            return RedirectToAction(nameof(Index));
        }
    }
}
