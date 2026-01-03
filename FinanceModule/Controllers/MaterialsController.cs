using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FinanceModule.Data;
using FinanceModule.Models;

namespace FinanceModule.Controllers
{
    public class MaterialsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaterialsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Materials
        public async Task<IActionResult> Index()
        {
            var materials = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .Where(m => m.IsActive)
                .OrderBy(m => m.MaterialCode)
                .ToListAsync();

            return View(materials);
        }

        // GET: Materials/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .Include(m => m.BOMParents)
                    .ThenInclude(b => b.ChildMaterial)
                .FirstOrDefaultAsync(m => m.MaterialId == id);

            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        // GET: Materials/Create
        public IActionResult Create()
        {
            ViewData["UnitOfMeasureId"] = new SelectList(_context.UnitOfMeasures.Where(u => u.IsActive), "UnitId", "UnitName");
            ViewData["MaterialTypeId"] = new SelectList(_context.MaterialTypes.Where(m => m.IsActive), "TypeId", "TypeName");
            return View();
        }

        // POST: Materials/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaterialCode,MaterialName,Description,UnitOfMeasureId,MaterialTypeId,GroupCode,UnitCost,WarehouseCode")] Material material)
        {
            if (ModelState.IsValid)
            {
                material.CreatedDate = DateTime.Now;
                material.CreatedBy = "Admin"; // TODO: Get from authentication
                material.IsActive = true;

                _context.Add(material);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Material created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["UnitOfMeasureId"] = new SelectList(_context.UnitOfMeasures.Where(u => u.IsActive), "UnitId", "UnitName", material.UnitOfMeasureId);
            ViewData["MaterialTypeId"] = new SelectList(_context.MaterialTypes.Where(m => m.IsActive), "TypeId", "TypeName", material.MaterialTypeId);
            return View(material);
        }

        // GET: Materials/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials.FindAsync(id);
            if (material == null)
            {
                return NotFound();
            }

            ViewData["UnitOfMeasureId"] = new SelectList(_context.UnitOfMeasures.Where(u => u.IsActive), "UnitId", "UnitName", material.UnitOfMeasureId);
            ViewData["MaterialTypeId"] = new SelectList(_context.MaterialTypes.Where(m => m.IsActive), "TypeId", "TypeName", material.MaterialTypeId);
            return View(material);
        }

        // POST: Materials/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaterialId,MaterialCode,MaterialName,Description,UnitOfMeasureId,MaterialTypeId,GroupCode,UnitCost,WarehouseCode,CreatedDate,CreatedBy")] Material material)
        {
            if (id != material.MaterialId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    material.ModifiedDate = DateTime.Now;
                    material.ModifiedBy = "Admin"; // TODO: Get from authentication
                    material.IsActive = true;

                    _context.Update(material);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Material updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaterialExists(material.MaterialId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["UnitOfMeasureId"] = new SelectList(_context.UnitOfMeasures.Where(u => u.IsActive), "UnitId", "UnitName", material.UnitOfMeasureId);
            ViewData["MaterialTypeId"] = new SelectList(_context.MaterialTypes.Where(m => m.IsActive), "TypeId", "TypeName", material.MaterialTypeId);
            return View(material);
        }

        // GET: Materials/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .FirstOrDefaultAsync(m => m.MaterialId == id);

            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        // POST: Materials/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material != null)
            {
                // Soft delete
                material.IsActive = false;
                material.ModifiedDate = DateTime.Now;
                material.ModifiedBy = "Admin"; // TODO: Get from authentication
                _context.Update(material);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Material deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MaterialExists(int id)
        {
            return _context.Materials.Any(e => e.MaterialId == id && e.IsActive);
        }
    }
}
