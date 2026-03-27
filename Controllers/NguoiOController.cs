using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;

namespace QLKTX.Controllers;

public class NguoiOController : Controller
{
    private readonly ApplicationDbContext _context;

    public NguoiOController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: NguoiO
    public async Task<IActionResult> Index()
    {
        var nguoiO = await _context.NguoiO
            .Include(n => n.Phong)
            .Where(n => n.TrangThai == "Đang ở")
            .ToListAsync();
        return View(nguoiO);
    }

    // GET: NguoiO/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View();
    }

    // POST: NguoiO/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HoTen,SoDienThoai,CMND,QueQuan,MaCongNhan,SoDienThoaiNguoiThan,QuanHe,PhongId,GhiChu")] NguoiO nguoiO)
    {
        if (ModelState.IsValid)
        {
            var phong = await _context.Phong.FindAsync(nguoiO.PhongId);
            if (phong != null)
            {
                phong.SoNguoiHienCo++;
                if (phong.SoNguoiHienCo >= phong.SucChua)
                    phong.TrangThai = "Đầy";
            }
            _context.Add(nguoiO);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(nguoiO);
    }

    // GET: NguoiO/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var nguoiO = await _context.NguoiO.FindAsync(id);
        if (nguoiO == null) return NotFound();

        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(nguoiO);
    }

    // POST: NguoiO/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,HoTen,SoDienThoai,QueQuan,CMND,MaCongNhan,SoDienThoaiNguoiThan,QuanHe,PhongId,GhiChu,TrangThai,NgayNhapO,NgayRaO")] NguoiO nguoiO)
    {
        if (id != nguoiO.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(nguoiO);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NguoiOExists(nguoiO.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(nguoiO);
    }

    // GET: NguoiO/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var nguoiO = await _context.NguoiO
            .Include(n => n.Phong)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (nguoiO == null) return NotFound();

        return View(nguoiO);
    }

    // POST: NguoiO/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var nguoiO = await _context.NguoiO.FindAsync(id);
        if (nguoiO != null)
        {
            var phong = await _context.Phong.FindAsync(nguoiO.PhongId);
            if (phong != null)
            {
                phong.SoNguoiHienCo--;
                if (phong.SoNguoiHienCo < phong.SucChua)
                    phong.TrangThai = "Trống";
            }
            _context.NguoiO.Remove(nguoiO);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool NguoiOExists(int id)
    {
        return _context.NguoiO.Any(e => e.Id == id);
    }
}
