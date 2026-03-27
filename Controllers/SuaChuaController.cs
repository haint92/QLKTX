using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;

namespace QLKTX.Controllers;

public class SuaChuaController : Controller
{
    private readonly ApplicationDbContext _context;

    public SuaChuaController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: SuaChua
    public async Task<IActionResult> Index()
    {
        var suaChua = await _context.SuaChua
            .Include(s => s.Phong)
            .OrderByDescending(s => s.NgayBaoCao)
            .ToListAsync();
        return View(suaChua);
    }

    // GET: SuaChua/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View();
    }

    // POST: SuaChua/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PhongId,MoTa,ChiPhi,NhanVienSua,GhiChu")] SuaChua suaChua)
    {
        if (ModelState.IsValid)
        {
            _context.Add(suaChua);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(suaChua);
    }

    // GET: SuaChua/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var suaChua = await _context.SuaChua.FindAsync(id);
        if (suaChua == null) return NotFound();

        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(suaChua);
    }

    // POST: SuaChua/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,PhongId,MoTa,TrangThai,NgayHoanThanh,ChiPhi,NhanVienSua,GhiChu")] SuaChua suaChua)
    {
        if (id != suaChua.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(suaChua);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SuaChuaExists(suaChua.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Phongs = await _context.Phong.ToListAsync();
        return View(suaChua);
    }

    // GET: SuaChua/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var suaChua = await _context.SuaChua
            .Include(s => s.Phong)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (suaChua == null) return NotFound();

        return View(suaChua);
    }

    // POST: SuaChua/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var suaChua = await _context.SuaChua.FindAsync(id);
        if (suaChua != null)
        {
            _context.SuaChua.Remove(suaChua);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool SuaChuaExists(int id)
    {
        return _context.SuaChua.Any(e => e.Id == id);
    }
}
