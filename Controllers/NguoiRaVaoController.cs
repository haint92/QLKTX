using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;

namespace QLKTX.Controllers;

public class NguoiRaVaoController : Controller
{
    private readonly ApplicationDbContext _context;

    public NguoiRaVaoController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: NguoiRaVao
    public async Task<IActionResult> Index()
    {
        var nguoiRaVao = await _context.NguoiRaVao
            .OrderByDescending(n => n.NgayGio)
            .Take(100)
            .ToListAsync();
        return View(nguoiRaVao);
    }

    // GET: NguoiRaVao/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NguoiRaVao/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HoTen,SoDienThoai,MoTa,LoaiRaVao,PhongId,GhiChu")] NguoiRaVao nguoiRaVao)
    {
        if (ModelState.IsValid)
        {
            _context.Add(nguoiRaVao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(nguoiRaVao);
    }

    // GET: NguoiRaVao/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var nguoiRaVao = await _context.NguoiRaVao
            .FirstOrDefaultAsync(m => m.Id == id);
        if (nguoiRaVao == null) return NotFound();

        return View(nguoiRaVao);
    }

    // POST: NguoiRaVao/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var nguoiRaVao = await _context.NguoiRaVao.FindAsync(id);
        if (nguoiRaVao != null)
        {
            _context.NguoiRaVao.Remove(nguoiRaVao);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
