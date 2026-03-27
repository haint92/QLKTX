using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;
using System.Diagnostics;

namespace QLKTX.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var totalPhong = await _context.Phong.CountAsync();
        var totalNguoiO = await _context.NguoiO.Where(n => n.TrangThai == "Đang ở").CountAsync();
        var totalVatTu = await _context.VatTu.SumAsync(v => v.SoLuong);
        var totalSuaChua = await _context.SuaChua.Where(s => s.TrangThai != "Đã sửa").CountAsync();
        var phongTrong = await _context.Phong.Where(p => p.TrangThai == "Trống").CountAsync();
        var phongBaoTri = await _context.Phong.Where(p => p.TrangThai == "Bảo trì").CountAsync();
        var chiPhiThang = await _context.SuaChua
            .Where(s => s.NgayBaoCao.Month == DateTime.Now.Month && s.NgayBaoCao.Year == DateTime.Now.Year)
            .SumAsync(s => s.ChiPhi);

        var phongs = await _context.Phong.ToListAsync();
        decimal dungLuongTB = phongs.Count > 0 ? (decimal)phongs.Sum(p => p.SucChua) / phongs.Count : 0;
        decimal tyLeLapDay = totalPhong > 0 ? (decimal)totalNguoiO * 100 / (totalPhong * (phongs.Count > 0 ? (decimal)phongs.Average(p => p.SucChua) : 1)) : 0;

        ViewBag.TotalPhong = totalPhong;
        ViewBag.TotalNguoiO = totalNguoiO;
        ViewBag.TotalVatTu = totalVatTu;
        ViewBag.TotalSuaChua = totalSuaChua;
        ViewBag.PhongTrong = phongTrong;
        ViewBag.PhongBaoTri = phongBaoTri;
        ViewBag.DungLuongTrungBinh = Math.Round(dungLuongTB, 1);
        ViewBag.TyLeLapDay = Math.Round(tyLeLapDay, 1);
        ViewBag.ChiPhiSuaChuaThang = chiPhiThang.ToString("C");

        return View();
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
