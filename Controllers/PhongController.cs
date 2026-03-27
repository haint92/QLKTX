using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;

namespace QLKTX.Controllers;

public class PhongController : Controller
{
    private readonly ApplicationDbContext _context;

    public PhongController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Phong
    public async Task<IActionResult> Index()
    {
        var phongs = await _context.Phong.Include(p => p.NguoiO).ToListAsync();
        return View(phongs);
    }

    // GET: Phong/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Phong/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SoPhong,Tang,SucChua,GiaThang,GhiChu")] Phong phong)
    {
        if (ModelState.IsValid)
        {
            _context.Add(phong);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(phong);
    }

    // GET: Phong/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var phong = await _context.Phong.FindAsync(id);
        if (phong == null) return NotFound();

        return View(phong);
    }

    // POST: Phong/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,SoPhong,Tang,SucChua,GiaThang,TrangThai,GhiChu")] Phong phong)
    {
        if (id != phong.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(phong);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PhongExists(phong.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(phong);
    }

    // GET: Phong/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var phong = await _context.Phong
            .FirstOrDefaultAsync(m => m.Id == id);
        if (phong == null) return NotFound();

        return View(phong);
    }

    // POST: Phong/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var phong = await _context.Phong.FindAsync(id);
        if (phong != null)
        {
            _context.Phong.Remove(phong);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Phong/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var phong = await _context.Phong
            .Include(p => p.NguoiO)
            .Include(p => p.SuaChua)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (phong == null) return NotFound();

        return View(phong);
    }

    private bool PhongExists(int id)
    {
        return _context.Phong.Any(e => e.Id == id);
    }
}
