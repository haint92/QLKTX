using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLKTX.Data;
using QLKTX.Models;

namespace QLKTX.Controllers;

public class VatTuController : Controller
{
    private readonly ApplicationDbContext _context;

    public VatTuController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: VatTu
    public async Task<IActionResult> Index()
    {
        var vatTu = await _context.VatTu.ToListAsync();
        return View(vatTu);
    }

    // GET: VatTu/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VatTu/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TenVatTu,SoLuong,DonVi,GiaTien,NhanSu,GhiChu")] VatTu vatTu)
    {
        if (ModelState.IsValid)
        {
            _context.Add(vatTu);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(vatTu);
    }

    // GET: VatTu/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var vatTu = await _context.VatTu.FindAsync(id);
        if (vatTu == null) return NotFound();

        return View(vatTu);
    }

    // POST: VatTu/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,TenVatTu,SoLuong,DonVi,GiaTien,NhanSu,GhiChu")] VatTu vatTu)
    {
        if (id != vatTu.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(vatTu);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VatTuExists(vatTu.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(vatTu);
    }

    // GET: VatTu/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var vatTu = await _context.VatTu
            .FirstOrDefaultAsync(m => m.Id == id);
        if (vatTu == null) return NotFound();

        return View(vatTu);
    }

    // POST: VatTu/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vatTu = await _context.VatTu.FindAsync(id);
        if (vatTu != null)
        {
            _context.VatTu.Remove(vatTu);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool VatTuExists(int id)
    {
        return _context.VatTu.Any(e => e.Id == id);
    }
}
