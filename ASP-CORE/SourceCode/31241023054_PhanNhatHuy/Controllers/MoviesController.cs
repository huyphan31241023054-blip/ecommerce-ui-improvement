using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241023054_PhanNhatHuy.Data;
using _31241023054_PhanNhatHuy.Models;

namespace _31241023054_PhanNhatHuy.Controllers;

public partial class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
    {
        _context = context;
        _env = env;
        _config = config;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Movies.Include(movie => movie.GenreObj).AsNoTracking().OrderBy(movie => movie.ID).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        var movie = await _context.Movies.Include(movie => movie.GenreObj).AsNoTracking().FirstOrDefaultAsync(movie => movie.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenresAsync();
        return View(new Movie { ReleaseDate = DateTime.Today.AddDays(30), Price = 5000, Rated = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")] Movie movie)
    {
        await ValidateGenreAsync(movie);
        ValidateImage(movie.PictureUpload);
        if (!ModelState.IsValid)
        {
            await LoadGenresAsync(movie.GenreID);
            return View(movie);
        }

        var uploadedPath = await SaveImageAsync(movie.PictureUpload);
        movie.PicturePath = uploadedPath ?? "/images/no-image.jpg";
        try
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteUploadedImage(uploadedPath);
            throw;
        }
        TempData["StatusMessage"] = "Đã thêm phim.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        await LoadGenresAsync(movie.GenreID);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")] Movie movie)
    {
        if (id != movie.ID) return NotFound();
        var stored = await _context.Movies.FindAsync(id);
        if (stored == null) return NotFound();
        await ValidateGenreAsync(movie);
        ValidateImage(movie.PictureUpload);
        if (!ModelState.IsValid)
        {
            movie.PicturePath = stored.PicturePath;
            await LoadGenresAsync(movie.GenreID);
            return View(movie);
        }

        var oldPath = stored.PicturePath;
        var uploadedPath = await SaveImageAsync(movie.PictureUpload);
        stored.Title = movie.Title;
        stored.Summary = movie.Summary;
        stored.ReleaseDate = movie.ReleaseDate;
        stored.Genre = movie.Genre;
        stored.GenreID = movie.GenreID;
        stored.Price = movie.Price;
        stored.Rated = movie.Rated;
        stored.PicturePath = uploadedPath ?? oldPath ?? "/images/no-image.jpg";
        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            DeleteUploadedImage(uploadedPath);
            throw;
        }
        if (uploadedPath != null) DeleteUploadedImage(oldPath);
        TempData["StatusMessage"] = "Đã lưu thay đổi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        var movie = await _context.Movies.Include(movie => movie.GenreObj).AsNoTracking().FirstOrDefaultAsync(movie => movie.ID == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.Include(movie => movie.GenreObj).FirstOrDefaultAsync(movie => movie.ID == id);
        if (movie == null) return NotFound();
        if (await _context.ChiTietHoaDons.AnyAsync(detail => detail.MaMovie == id))
        {
            ModelState.AddModelError("", "Phim đã có trong đơn hàng, hãy giữ lại để tra cứu đơn hàng.");
            return View("Delete", movie);
        }
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        DeleteUploadedImage(movie.PicturePath);
        TempData["StatusMessage"] = "Đã xóa phim.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadGenresAsync(int? selectedId = null)
    {
        ViewData["GenreID"] = new SelectList(await _context.Genres.AsNoTracking().OrderBy(genre => genre.Name).ToListAsync(), "ID", "Name", selectedId);
    }

    private async Task ValidateGenreAsync(Movie movie)
    {
        // The dropdown supplies the foreign key. Derive the legacy Genre string server-side.
        movie.Genre = movie.GenreID?.ToString();
        ModelState.Remove(nameof(Movie.Genre));
        if (!await _context.Genres.AnyAsync(genre => genre.ID == movie.GenreID))
            ModelState.AddModelError(nameof(Movie.GenreID), "Chọn một thể loại đã tạo.");
    }

    private void ValidateImage(IFormFile file)
    {
        if (file == null || file.Length == 0) return;
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length > 5 * 1024 * 1024 || !new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(extension))
        {
            ModelState.AddModelError(nameof(Movie.PictureUpload), "Chọn ảnh JPG, PNG, GIF hoặc WebP tối đa 5 MB.");
            return;
        }
        using var stream = file.OpenReadStream();
        Span<byte> header = stackalloc byte[12];
        var read = stream.Read(header);
        var valid = (extension is ".jpg" or ".jpeg") && read >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff
            || extension == ".png" && read >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            || extension == ".gif" && read >= 6 && (header[..6].SequenceEqual("GIF87a"u8) || header[..6].SequenceEqual("GIF89a"u8))
            || extension == ".webp" && read >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8);
        if (!valid) ModelState.AddModelError(nameof(Movie.PictureUpload), "Nội dung tệp không phải định dạng ảnh đã chọn.");
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0) return null;
        var folder = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(folder);
        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
        var fullPath = Path.Combine(folder, name);
        try
        {
            await using var stream = System.IO.File.Create(fullPath);
            await file.CopyToAsync(stream);
        }
        catch
        {
            System.IO.File.Delete(fullPath);
            throw;
        }
        return "/images/" + name;
    }

    private void DeleteUploadedImage(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;
        var name = Path.GetFileName(imagePath);
        // Only delete generated upload names, preserving supplied artwork and the fallback.
        if (Guid.TryParseExact(Path.GetFileNameWithoutExtension(name), "N", out _))
            System.IO.File.Delete(Path.Combine(_env.WebRootPath, "images", name));
    }
}
