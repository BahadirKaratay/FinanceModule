using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FinanceModule.Data;
using FinanceModule.Models;

namespace FinanceModule.Controllers
{
    public class BOMController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BOMController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BOM
        public async Task<IActionResult> Index()
        {
            // Get all parent materials (finished products that have BOM)
            var parentMaterials = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .Include(m => m.BOMParents)
                .Where(m => m.IsActive && m.BOMParents.Any(b => b.IsActive))
                .OrderBy(m => m.MaterialCode)
                .ToListAsync();

            return View(parentMaterials);
        }

        // GET: BOM/Tree/5
        public async Task<IActionResult> Tree(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var material = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .FirstOrDefaultAsync(m => m.MaterialId == id && m.IsActive);

            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        // GET: BOM/GetTreeData/5
        [HttpGet]
        public async Task<IActionResult> GetTreeData(int id)
        {
            var treeData = await BuildTreeData(id);
            return Json(treeData);
        }

        private async Task<object> BuildTreeData(int materialId)
        {
            var material = await _context.Materials
                .Include(m => m.UnitOfMeasure)
                .Include(m => m.MaterialType)
                .FirstOrDefaultAsync(m => m.MaterialId == materialId);

            if (material == null)
                return null;

            var children = await _context.BOMs
                .Include(b => b.ChildMaterial)
                    .ThenInclude(m => m.UnitOfMeasure)
                .Include(b => b.ChildMaterial)
                    .ThenInclude(m => m.MaterialType)
                .Include(b => b.UnitOfMeasure)
                .Where(b => b.ParentMaterialId == materialId && b.IsActive)
                .OrderBy(b => b.SequenceNumber)
                .Select(b => new
                {
                    id = b.BOMId,
                    materialId = b.ChildMaterialId,
                    text = $"{b.ChildMaterial.MaterialCode} - {b.ChildMaterial.MaterialName}",
                    quantity = b.Quantity,
                    unit = b.UnitOfMeasure.UnitCode,
                    materialType = b.ChildMaterial.MaterialType.TypeName,
                    groupCode = b.ChildMaterial.GroupCode,
                    notes = b.Notes,
                    icon = GetIconByMaterialType(b.ChildMaterial.MaterialType.TypeCode)
                })
                .ToListAsync();

            return new
            {
                id = material.MaterialId,
                text = $"{material.MaterialCode} - {material.MaterialName}",
                materialType = material.MaterialType.TypeName,
                unit = material.UnitOfMeasure.UnitCode,
                icon = GetIconByMaterialType(material.MaterialType.TypeCode),
                children = children,
                state = new { opened = true }
            };
        }

        private string GetIconByMaterialType(string typeCode)
        {
            return typeCode switch
            {
                "RAW" => "bi-box text-success",
                "SEMI" => "bi-box-seam text-warning",
                "FINISHED" => "bi-box-seam-fill text-primary",
                "PACKAGING" => "bi-archive text-info",
                "CONSUMABLE" => "bi-droplet text-secondary",
                _ => "bi-circle text-muted"
            };
        }

        // GET: BOM/Manage/5
        public async Task<IActionResult> Manage(int? id)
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
                    .ThenInclude(m => m.UnitOfMeasure)
                .Include(m => m.BOMParents)
                    .ThenInclude(b => b.UnitOfMeasure)
                .FirstOrDefaultAsync(m => m.MaterialId == id && m.IsActive);

            if (material == null)
            {
                return NotFound();
            }

            ViewData["AvailableMaterials"] = new SelectList(
                _context.Materials.Where(m => m.IsActive && m.MaterialId != id).OrderBy(m => m.MaterialCode),
                "MaterialId",
                "MaterialName",
                null,
                "MaterialCode");

            ViewData["UnitOfMeasures"] = new SelectList(_context.UnitOfMeasures.Where(u => u.IsActive), "UnitId", "UnitName");

            return View(material);
        }

        // POST: BOM/AddComponent
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComponent([Bind("ParentMaterialId,ChildMaterialId,Quantity,UnitOfMeasureId,Notes")] BOM bom)
        {
            if (ModelState.IsValid)
            {
                // Get max sequence number
                var maxSequence = await _context.BOMs
                    .Where(b => b.ParentMaterialId == bom.ParentMaterialId && b.IsActive)
                    .MaxAsync(b => (int?)b.SequenceNumber) ?? 0;

                bom.SequenceNumber = maxSequence + 1;
                bom.CreatedDate = DateTime.Now;
                bom.CreatedBy = "Admin"; // TODO: Get from authentication
                bom.IsActive = true;

                _context.Add(bom);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Component added successfully!";
                return RedirectToAction(nameof(Manage), new { id = bom.ParentMaterialId });
            }

            return RedirectToAction(nameof(Manage), new { id = bom.ParentMaterialId });
        }

        // POST: BOM/RemoveComponent/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveComponent(int id)
        {
            var bom = await _context.BOMs.FindAsync(id);
            if (bom != null)
            {
                bom.IsActive = false;
                bom.ModifiedDate = DateTime.Now;
                bom.ModifiedBy = "Admin"; // TODO: Get from authentication
                _context.Update(bom);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Component removed successfully!";
                return RedirectToAction(nameof(Manage), new { id = bom.ParentMaterialId });
            }

            return NotFound();
        }

        // POST: BOM/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int id, decimal quantity)
        {
            var bom = await _context.BOMs.FindAsync(id);
            if (bom != null)
            {
                bom.Quantity = quantity;
                bom.ModifiedDate = DateTime.Now;
                bom.ModifiedBy = "Admin"; // TODO: Get from authentication
                _context.Update(bom);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
    }
}
