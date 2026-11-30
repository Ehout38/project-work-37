using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers;

[Authorize]
public class NotesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var notes = db.Notes.Where(x => x.UserId == userId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            notes = notes.Where(x => x.Title.Contains(term) || x.Content.Contains(term));
        }
        ViewBag.Search = search;
        return View("~/Views/NotesIndex.cshtml", await notes.OrderByDescending(x => x.CreatedAt).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NoteInput input)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter a title and note text.";
            return RedirectToAction(nameof(Index));
        }

        db.Notes.Add(new Note
        {
            Title = input.Title.Trim(),
            Content = input.Content.Trim(),
            UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value)
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var note = await db.Notes.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (note is null) return NotFound();

        db.Notes.Remove(note);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
