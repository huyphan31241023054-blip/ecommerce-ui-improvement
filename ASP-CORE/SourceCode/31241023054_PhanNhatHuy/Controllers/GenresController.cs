using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241023054_PhanNhatHuy.Data;
using _31241023054_PhanNhatHuy.Models;

namespace _31241023054_PhanNhatHuy.Controllers;

public class GenresController : Controller
{
    private readonly ApplicationDbContext _context;
    public GenresController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Genres.Include(genre => genre.Movies).AsNoTracking().OrderBy(genre => genre.ID).ToListAsync());
    public IActionResult Create() => View(new Genre());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        var genre = await _context.Genres.Include(genre => genre.Movies).AsNoTracking().FirstOrDefaultAsync(genre => genre.ID == id);
        return genre == null ? NotFound() : View(genre);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        var genre = await _context.Genres.FindAsync(id);
        return genre == null ? NotFound() : View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,Name")] Genre genre)
    {
        if (id != genre.ID) return NotFound();
        if (!ModelState.IsValid) return View(genre);
        var stored = await _context.Genres.FindAsync(id);
        if (stored == null) return NotFound();
        stored.Name = genre.Name;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        var genre = await _context.Genres.Include(genre => genre.Movies).AsNoTracking().FirstOrDefaultAsync(genre => genre.ID == id);
        return genre == null ? NotFound() : View(genre);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _context.Genres.Include(genre => genre.Movies).FirstOrDefaultAsync(genre => genre.ID == id);
        if (genre == null) return NotFound();
        if (genre.Movies.Count > 0)
        {
            ModelState.AddModelError("", "Thể loại đang có phim. Hãy chuyển hoặc xóa các phim trước.");
            return View("Delete", genre);
        }
        _context.Genres.Remove(genre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
