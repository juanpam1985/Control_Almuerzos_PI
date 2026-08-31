using Control_Almuerzos.Data;
using Control_Almuerzos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class AreasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AreasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Areas
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var query = _context.Areas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                query = query.Where(a => a.Nombre.Contains(buscar));
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                if (estado == "activos")
                {
                    query = query.Where(a => a.Activo);
                }
                else if (estado == "inactivos")
                {
                    query = query.Where(a => !a.Activo);
                }
            }

            var lista = await query
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;

            return View(lista);
        }

        // GET: Areas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var area = await _context.Areas
                .FirstOrDefaultAsync(m => m.Id == id);

            if (area == null)
                return NotFound();

            return View(area);
        }

        // GET: Areas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Areas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Area area)
        {
            if (await _context.Areas.AnyAsync(a => a.Nombre == area.Nombre))
            {
                ModelState.AddModelError("Nombre", "Ya existe un área con ese nombre.");
            }

            if (ModelState.IsValid)
            {
                area.FechaCreacion = DateTime.Now;
                _context.Add(area);
                await _context.SaveChangesAsync();
                TempData["OK"] = "Área creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            return View(area);
        }

        // GET: Areas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var area = await _context.Areas.FindAsync(id);

            if (area == null)
                return NotFound();

            return View(area);
        }

        // POST: Areas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Area area)
        {
            if (id != area.Id)
                return NotFound();

            if (await _context.Areas.AnyAsync(a => a.Nombre == area.Nombre && a.Id != area.Id))
            {
                ModelState.AddModelError("Nombre", "Ya existe otra área con ese nombre.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(area);
                    await _context.SaveChangesAsync();
                    TempData["OK"] = "Área actualizada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AreaExists(area.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(area);
        }

        // GET: Areas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var area = await _context.Areas
                .FirstOrDefaultAsync(m => m.Id == id);

            if (area == null)
                return NotFound();

            return View(area);
        }

        // POST: Areas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var area = await _context.Areas.FindAsync(id);

            if (area != null)
            {
                var tieneEmpleados = await _context.Empleados.AnyAsync(e => e.AreaId == id);

                if (tieneEmpleados)
                {
                    area.Activo = false;
                    _context.Update(area);
                    TempData["OK"] = "El área tiene empleados relacionados. Se desactivó en lugar de eliminarse.";
                }
                else
                {
                    _context.Areas.Remove(area);
                    TempData["OK"] = "Área eliminada correctamente.";
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AreaExists(int id)
        {
            return _context.Areas.Any(e => e.Id == id);
        }
    }
}