using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;
using System.Globalization;

namespace QLKTX.Controllers;

public class ReportController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Report/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        // Thống kê cơ bản
        var totalPhong = await _context.Phong.CountAsync();
        var totalNguoiO = await _context.NguoiO.Where(n => n.TrangThai == "Đang ở").CountAsync();
        var phongTrong = await _context.Phong.Where(p => p.TrangThai == "Trống").CountAsync();
        var phongBaoTri = await _context.Phong.Where(p => p.TrangThai == "Bảo trì").CountAsync();

        // Doanh thu tháng
        var currentMonth = DateTime.Now.Month;
        var currentYear = DateTime.Now.Year;
        var phongs = await _context.Phong.ToListAsync();
        var doanhThuThang = phongs.Where(p => p.NguoiO.Any(no => no.TrangThai == "Đang ở"))
            .Sum(p => p.GiaThang * p.NguoiO.Count(no => no.TrangThai == "Đang ở"));

        // Chi phí sửa chữa tháng
        var chiPhiThang = await _context.SuaChua
            .Where(s => s.NgayBaoCao.Month == currentMonth && s.NgayBaoCao.Year == currentYear)
            .SumAsync(s => s.ChiPhi);

        ViewBag.TotalPhong = totalPhong;
        ViewBag.TotalNguoiO = totalNguoiO;
        ViewBag.PhongTrong = phongTrong;
        ViewBag.PhongBaoTri = phongBaoTri;
        ViewBag.DoanhThuThang = doanhThuThang.ToString("C0", CultureInfo.GetCultureInfo("vi-VN"));
        ViewBag.ChiPhiThang = chiPhiThang.ToString("C0", CultureInfo.GetCultureInfo("vi-VN"));

        return View();
    }

    // GET: Report/ChartPhongTheoTang
    [HttpGet]
    public async Task<IActionResult> ChartPhongTheoTang()
    {
        var data = await _context.Phong
            .GroupBy(p => p.Tang)
            .Select(g => new
            {
                tang = g.Key,
                soPhong = g.Count(),
                trống = g.Count(p => p.TrangThai == "Trống"),
                đầy = g.Count(p => p.TrangThai == "Đầy"),
                bảoTrì = g.Count(p => p.TrangThai == "Bảo trì")
            })
            .OrderBy(x => x.tang)
            .ToListAsync();

        return Json(data);
    }

    // GET: Report/ChartChiPhiSuaChuaThang
    [HttpGet]
    public async Task<IActionResult> ChartChiPhiSuaChuaThang()
    {
        var currentYear = DateTime.Now.Year;
        var data = await _context.SuaChua
            .Where(s => s.NgayBaoCao.Year == currentYear)
            .GroupBy(s => s.NgayBaoCao.Month)
            .Select(g => new
            {
                tháng = g.Key,
                chiPhi = g.Sum(s => s.ChiPhi),
                sốYêuCầu = g.Count()
            })
            .OrderBy(x => x.tháng)
            .ToListAsync();

        return Json(data);
    }

    // GET: Report/ChartNguoiRaVaoThang
    [HttpGet]
    public async Task<IActionResult> ChartNguoiRaVaoThang()
    {
        var currentMonth = DateTime.Now.Month;
        var currentYear = DateTime.Now.Year;
        
        var data = await _context.NguoiRaVao
            .Where(n => n.NgayGio.Month == currentMonth && n.NgayGio.Year == currentYear)
            .GroupBy(n => new { n.NgayGio.Day, n.LoaiRaVao })
            .Select(g => new
            {
                ngày = g.Key.Day,
                loaiRaVao = g.Key.LoaiRaVao,
                sốLượng = g.Count()
            })
            .OrderBy(x => x.ngày)
            .ToListAsync();

        return Json(data);
    }

    // GET: Report/TaiChinhThang
    public async Task<IActionResult> TaiChinhThang(int? year, int? month)
    {
        year = year ?? DateTime.Now.Year;
        month = month ?? DateTime.Now.Month;

        // Doanh thu
        var phongs = await _context.Phong.Include(p => p.NguoiO).ToListAsync();
        var doanhThu = phongs
            .Where(p => p.NguoiO.Any(no => no.TrangThai == "Đang ở"))
            .Sum(p => p.GiaThang * p.NguoiO.Count(no => no.TrangThai == "Đang ở"));

        // Chi phí sửa chữa
        var chiPhiSuaChua = await _context.SuaChua
            .Where(s => s.NgayBaoCao.Month == month && s.NgayBaoCao.Year == year)
            .SumAsync(s => s.ChiPhi);

        // Chi phí vật tư (nhập trong tháng)
        var chiPhiVatTu = await _context.VatTu
            .Where(v => v.NgayNhap.Month == month && v.NgayNhap.Year == year)
            .SumAsync(v => v.GiaTien * v.SoLuong);

        var tổngChiPhi = chiPhiSuaChua + chiPhiVatTu;
        var lợiNhuận = doanhThu - tổngChiPhi;

        var result = new
        {
            tháng = new DateTime(year.Value, month.Value, 1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("vi-VN")),
            doanhThu = Math.Round(doanhThu, 0),
            chiPhiSuaChua = Math.Round(chiPhiSuaChua, 0),
            chiPhiVatTu = Math.Round(chiPhiVatTu, 0),
            tổngChiPhi = Math.Round(tổngChiPhi, 0),
            lợiNhuận = Math.Round(lợiNhuận, 0)
        };

        return View(result);
    }

    // GET: Report/NguoiRaVao
    public async Task<IActionResult> NguoiRaVao(DateTime? fromDate, DateTime? toDate)
    {
        fromDate = fromDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        toDate = toDate ?? DateTime.Now;

        var data = await _context.NguoiRaVao
            .Where(n => n.NgayGio >= fromDate && n.NgayGio <= toDate)
            .Include(n => n.Phong)
            .OrderByDescending(n => n.NgayGio)
            .ToListAsync();

        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

        return View(data);
    }

    // GET: Report/SuaChuaThang
    public async Task<IActionResult> SuaChuaThang(int? year, int? month)
    {
        year = year ?? DateTime.Now.Year;
        month = month ?? DateTime.Now.Month;

        var data = await _context.SuaChua
            .Where(s => s.NgayBaoCao.Month == month && s.NgayBaoCao.Year == year)
            .Include(s => s.Phong)
            .OrderByDescending(s => s.NgayBaoCao)
            .ToListAsync();

        var monthName = new DateTime(year.Value, month.Value, 1).ToString("MMMM yyyy", CultureInfo.GetCultureInfo("vi-VN"));
        ViewBag.ThangNam = monthName;

        var summary = new
        {
            tổngYêuCầu = data.Count,
            đã = data.Count(s => s.TrangThai == "Đã sửa"),
            đang = data.Count(s => s.TrangThai == "Đang sửa"),
            chưa = data.Count(s => s.TrangThai == "Chưa sửa"),
            tổngChiPhi = data.Sum(s => s.ChiPhi)
        };

        ViewBag.Summary = summary;

        return View(data);
    }

    // GET: Report/KhaNangChoBo
    public async Task<IActionResult> KhaNangChoBo()
    {
        var phongs = await _context.Phong
            .Include(p => p.NguoiO)
            .ToListAsync();

        var data = phongs
            .Select(p => new
            {
                p.Id,
                p.SoPhong,
                p.Tang,
                p.SucChua,
                soNguoiHienCo = p.NguoiO.Count(n => n.TrangThai == "Đang ở"),
                khaNangCo = p.SucChua - p.NguoiO.Count(n => n.TrangThai == "Đang ở"),
                p.TrangThai,
                p.GiaThang,
                p.GhiChu
            })
            .OrderBy(p => p.Tang)
            .ThenBy(p => p.SoPhong)
            .ToList();

        return View(data);
    }

    // GET: Report/VatTuTon
    public async Task<IActionResult> VatTuTon()
    {
        var data = await _context.VatTu
            .OrderBy(v => v.TenVatTu)
            .ToListAsync();

        var summary = new
        {
            tổngLoại = data.Count,
            tổngSố = data.Sum(v => v.SoLuong),
            tổngGiáTrị = data.Sum(v => v.GiaTien * v.SoLuong)
        };

        ViewBag.Summary = summary;

        return View(data);
    }
}
