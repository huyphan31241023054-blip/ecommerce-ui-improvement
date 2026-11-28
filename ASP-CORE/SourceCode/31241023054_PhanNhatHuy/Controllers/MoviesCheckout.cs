using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241023054_PhanNhatHuy.Extension;
using _31241023054_PhanNhatHuy.Models;

namespace _31241023054_PhanNhatHuy.Controllers;

public partial class MoviesController
{
    private const string CartKey = "HoaDon";
    private const string CheckoutKey = "CheckoutToken";
    private const string CompletedKey = "CompletedCheckoutToken";

    // Reload prices and availability from SQL Server before displaying or saving a cart.
    private async Task<HoaDon> LoadCartAsync()
    {
        var cart = HttpContext.Session.Get<HoaDon>(CartKey);
        var ids = cart.ChiTietHoaDons.Select(item => item.MaMovie).ToList();
        var movies = await _context.Movies.AsNoTracking()
            .Where(movie => ids.Contains(movie.ID)).ToDictionaryAsync(movie => movie.ID);
        foreach (var item in cart.ChiTietHoaDons.ToList())
        {
            if (!movies.TryGetValue(item.MaMovie, out var movie))
            {
                cart.ChiTietHoaDons.Remove(item);
                TempData["CartNotice"] = "Một sản phẩm đã ngừng bán và được bỏ khỏi giỏ hàng.";
                continue;
            }
            item.MovieObj = movie;
            item.DonGia = movie.Price;
            item.TenSanPham = movie.Title;
        }
        SaveCart(cart);
        return cart;
    }

    private void SaveCart(HoaDon cart)
    {
        cart.TongTien = cart.ChiTietHoaDons.Sum(item => item.SoLuong * item.DonGia);
        HttpContext.Session.Set(CartKey, cart);
    }

    [HttpGet]
    public async Task<IActionResult> Cart()
    {
        return View("AddToCart", await LoadCartAsync());
    }

    // GET displays the cart so refreshing a page never adds another item.
    [HttpGet]
    public IActionResult AddToCart() => RedirectToAction(nameof(Cart));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id)
    {
        var movie = await _context.Movies.AsNoTracking().SingleOrDefaultAsync(movie => movie.ID == id);
        if (movie == null) return NotFound();
        var cart = await LoadCartAsync();
        var item = cart.ChiTietHoaDons.SingleOrDefault(item => item.MaMovie == id);
        if (item == null)
        {
            cart.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = id, MovieObj = movie, SoLuong = 1,
                DonGia = movie.Price, TenSanPham = movie.Title
            });
        }
        else if (item.SoLuong < 99)
        {
            item.SoLuong++;
        }
        else
        {
            TempData["CartNotice"] = "Mỗi sản phẩm được đặt tối đa 99 bản trong một đơn.";
        }
        SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCart(int id, int quantity)
    {
        if (quantity < 1 || quantity > 99)
        {
            TempData["CartNotice"] = "Số lượng phải từ 1 đến 99.";
            return RedirectToAction(nameof(Cart));
        }
        var cart = await LoadCartAsync();
        var item = cart.ChiTietHoaDons.SingleOrDefault(item => item.MaMovie == id);
        if (item != null) item.SoLuong = quantity;
        SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(int maMovies)
    {
        var cart = await LoadCartAsync();
        var item = cart.ChiTietHoaDons.SingleOrDefault(item => item.MaMovie == maMovies);
        if (item != null) cart.ChiTietHoaDons.Remove(item);
        SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = await LoadCartAsync();
        if (cart.ChiTietHoaDons.Count == 0)
        {
            TempData["CartNotice"] = "Giỏ hàng đang trống. Hãy chọn sản phẩm trước khi đặt hàng.";
            return RedirectToAction(nameof(Cart));
        }
        var token = HttpContext.Session.GetString(CheckoutKey) ?? Guid.NewGuid().ToString();
        HttpContext.Session.SetString(CheckoutKey, token);
        ViewBag.CheckoutToken = token;
        ViewBag.Cart = cart;
        return View(new ShippingDetail { ReleaseDate = DateTime.Today.AddDays(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        [Bind("Name,Email,Address,Mobile,ReleaseDate")] ShippingDetail detail, string checkoutToken)
    {
        var sessionToken = HttpContext.Session.GetString(CheckoutKey);
        var completedToken = HttpContext.Session.GetString(CompletedKey);
        if (!Guid.TryParse(checkoutToken, out var token) ||
            (checkoutToken != sessionToken && checkoutToken != completedToken))
        {
            TempData["CartNotice"] = "Phiên đặt hàng đã hết hạn. Vui lòng kiểm tra lại giỏ hàng.";
            return RedirectToAction(nameof(Cart));
        }

        var existing = await _context.HoaDons.AsNoTracking()
            .SingleOrDefaultAsync(order => order.CheckoutToken == token);
        if (existing != null) return CompleteOrder(existing);

        var cart = await LoadCartAsync();
        if (cart.ChiTietHoaDons.Count == 0)
            ModelState.AddModelError("", "Giỏ hàng đang trống, chưa thể đặt hàng.");
        if (detail.ReleaseDate.Date < DateTime.Today)
            ModelState.AddModelError(nameof(detail.ReleaseDate), "Ngày giao phải từ hôm nay trở đi.");
        if (!ModelState.IsValid)
        {
            ViewBag.CheckoutToken = checkoutToken;
            ViewBag.Cart = cart;
            return View(detail);
        }

        var order = new HoaDon
        {
            CheckoutToken = token, NgayLap = DateTime.Now,
            TongTien = cart.TongTien, ShippingDetailObj = detail,
            ChiTietHoaDons = cart.ChiTietHoaDons.Select(item => new ChiTietHoaDon
            {
                MaMovie = item.MaMovie, SoLuong = item.SoLuong,
                DonGia = item.DonGia, TenSanPham = item.TenSanPham
            }).ToList()
        };
        _context.HoaDons.Add(order);
        try
        {
            // EF saves the order, its address and all lines in one transaction.
            // A unique checkout token prevents duplicate orders on a repeated submit.
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _context.ChangeTracker.Clear();
            existing = await _context.HoaDons.AsNoTracking()
                .SingleOrDefaultAsync(saved => saved.CheckoutToken == token);
            if (existing != null) return CompleteOrder(existing);
            ModelState.AddModelError("", "Chưa lưu được đơn hàng. Giỏ hàng được giữ lại để bạn thử lại.");
            ViewBag.CheckoutToken = checkoutToken;
            ViewBag.Cart = cart;
            return View(detail);
        }

        var body = new StringBuilder("<h2>Đơn đặt hàng mới</h2><ul>");
        foreach (var item in order.ChiTietHoaDons)
            body.Append($"<li>{item.SoLuong} × {System.Net.WebUtility.HtmlEncode(item.TenSanPham)} — {item.DonGia * item.SoLuong:N0} đ</li>");
        body.Append($"</ul><p>Tổng tiền: {order.TongTien:N0} đ</p>");
        body.Append($"<p>Người nhận: {System.Net.WebUtility.HtmlEncode(detail.Name)}<br>Địa chỉ: {System.Net.WebUtility.HtmlEncode(detail.Address)}<br>Điện thoại: {System.Net.WebUtility.HtmlEncode(detail.Mobile)}</p>");
        var gmail = _config["Email:Address"];
        var sent = await EmailServiceNew.SendMailGoogleSmtp(gmail, detail.Email,
            $"Xác nhận đơn hàng #{order.MaHoaDon}", body.ToString(), gmail, _config["Email:AppPassword"]);
        TempData["EmailNotice"] = sent
            ? "Email xác nhận đã được gửi."
            : "Đơn hàng đã được lưu. Email xác nhận chưa gửi được, vui lòng kiểm tra cấu hình SMTP.";
        return CompleteOrder(order);
    }

    private IActionResult CompleteOrder(HoaDon order)
    {
        if (HttpContext.Session.GetString(CheckoutKey) == order.CheckoutToken.ToString())
        {
            HttpContext.Session.Remove(CartKey);
            HttpContext.Session.Remove(CheckoutKey);
        }
        HttpContext.Session.SetString(CompletedKey, order.CheckoutToken.ToString());
        return RedirectToAction(nameof(CheckoutCompleted), new { id = order.MaHoaDon });
    }

    [HttpGet]
    public async Task<IActionResult> CheckoutCompleted(int id)
    {
        if (!Guid.TryParse(HttpContext.Session.GetString(CompletedKey), out var token))
            return RedirectToAction(nameof(Index));
        var order = await _context.HoaDons.AsNoTracking().Include(order => order.ChiTietHoaDons)
            .SingleOrDefaultAsync(order => order.MaHoaDon == id && order.CheckoutToken == token);
        return order == null ? NotFound() : View(order);
    }
}
