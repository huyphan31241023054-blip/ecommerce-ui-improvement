using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _31241023054_PhanNhatHuy.Models;

namespace _31241023054_PhanNhatHuy.Controllers;

public class HomeController : Controller
{
    // Trang chủ của cửa hàng là danh mục phim (route mặc định Movies/Index).
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Movies");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
