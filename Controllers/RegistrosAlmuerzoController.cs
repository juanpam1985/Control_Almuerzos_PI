using Control_Almuerzos.Data;
using Control_Almuerzos.Models;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class RegistrosAlmuerzoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrosAlmuerzoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RegistrosAlmuerzo
        public async Task<IActionResult> Index(
            string? codigo,
            string? nombre,
            int? areaId,
            string? tipoAlmuerzo,
            DateTime? fechaDesde,
            DateTime? fechaHasta,
            string? estado)
        {
            var query = _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(codigo))
            {
                codigo = codigo.Trim();
                query = query.Where(r => r.Empleado.Codigo.Contains(codigo));
            }

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                nombre = nombre.Trim();
                query = query.Where(r =>
                    r.Empleado.Nombres.Contains(nombre) ||
                    r.Empleado.Apellidos.Contains(nombre));
            }

            if (areaId.HasValue && areaId.Value > 0)
            {
                query = query.Where(r => r.Empleado.AreaId == areaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(tipoAlmuerzo))
            {
                query = query.Where(r => r.TipoAlmuerzo == tipoAlmuerzo);
            }

            if (fechaDesde.HasValue)
            {
                var desde = fechaDesde.Value.Date;
                query = query.Where(r => r.FechaRegistro >= desde);
            }

            if (fechaHasta.HasValue)
            {
                var hasta = fechaHasta.Value.Date;
                query = query.Where(r => r.FechaRegistro <= hasta);
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(r => r.Estado == estado);
            }

            var lista = await query
                .OrderByDescending(r => r.FechaRegistro)
                .ThenByDescending(r => r.HoraRegistro)
                .ToListAsync();

            ViewBag.Codigo = codigo;
            ViewBag.Nombre = nombre;
            ViewBag.AreaId = areaId;
            ViewBag.TipoAlmuerzo = tipoAlmuerzo;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");
            ViewBag.Estado = estado;

            await CargarAreas(areaId);

            return View(lista ?? new List<RegistroAlmuerzo>());
        }


        // GET: RegistrosAlmuerzo/Create
        public async Task<IActionResult> Create()
        {
            var vm = new RegistroManualViewModel
            {
                FechaRegistro = DateTime.Today,
                HoraRegistro = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0),
                Empleados = await ObtenerEmpleadosActivos()
            };

            return View(vm);
        }

        // POST: RegistrosAlmuerzo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistroManualViewModel model)
        {
            model.Empleados = await ObtenerEmpleadosActivos();

            if (model.TipoAlmuerzo != "Almuerzo completo" && model.TipoAlmuerzo != "Solo segundo")
            {
                ModelState.AddModelError("TipoAlmuerzo", "El tipo de almuerzo no es válido.");
            }

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(e => e.Id == model.EmpleadoId && e.Activo);

            if (empleado == null)
            {
                ModelState.AddModelError("EmpleadoId", "El empleado no existe o está inactivo.");
            }

            bool yaExiste = await _context.RegistrosAlmuerzo.AnyAsync(r =>
                r.EmpleadoId == model.EmpleadoId &&
                r.FechaRegistro == model.FechaRegistro.Date &&
                r.Estado == "ACTIVO");

            if (yaExiste)
            {
                ModelState.AddModelError("EmpleadoId", "El empleado ya tiene un registro activo para esa fecha.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var fechaHora = model.FechaRegistro.Date.Add(model.HoraRegistro);
            var usuario = User.Identity?.Name ?? "Sistema";

            var registro = new RegistroAlmuerzo
            {
                EmpleadoId = model.EmpleadoId,
                TipoAlmuerzo = model.TipoAlmuerzo,
                FechaRegistro = model.FechaRegistro.Date,
                HoraRegistro = new TimeSpan(model.HoraRegistro.Hours, model.HoraRegistro.Minutes, 0),
                FechaHoraRegistro = fechaHora,
                OrigenRegistro = "Manual",
                UsuarioRegistro = usuario,
                Impreso = false,
                Observacion = string.IsNullOrWhiteSpace(model.Observacion) ? "Registro ingresado manualmente." : model.Observacion.Trim(),
                Estado = "ACTIVO"
            };

            _context.RegistrosAlmuerzo.Add(registro);
            await _context.SaveChangesAsync();

            _context.AuditoriaRegistros.Add(new AuditoriaRegistro
            {
                RegistroAlmuerzoId = registro.Id,
                Accion = "REGISTRO MANUAL",
                Usuario = usuario,
                FechaHora = DateTime.Now,
                Observacion = registro.Observacion
            });

            await _context.SaveChangesAsync();

            TempData["OK"] = "Registro manual creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: RegistrosAlmuerzo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var registro = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (registro == null)
                return NotFound();

            return View(registro);
        }

        // POST: RegistrosAlmuerzo/Anular/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            var registro = await _context.RegistrosAlmuerzo.FindAsync(id);

            if (registro != null)
            {
                registro.Estado = "ANULADO";
                _context.Update(registro);

                var auditoria = new AuditoriaRegistro
                {
                    RegistroAlmuerzoId = registro.Id,
                    Accion = "ANULACION",
                    Usuario = User.Identity?.Name ?? "Sistema",
                    FechaHora = DateTime.Now,
                    Observacion = "Registro anulado desde panel administrativo."
                };

                _context.AuditoriaRegistros.Add(auditoria);

                await _context.SaveChangesAsync();

                TempData["OK"] = "Registro anulado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task<List<Empleado>> ObtenerEmpleadosActivos()
        {
            return await _context.Empleados
                .Include(e => e.Area)
                .Where(e => e.Activo)
                .OrderBy(e => e.Apellidos)
                .ThenBy(e => e.Nombres)
                .ToListAsync();
        }

        private async Task CargarAreas(int? seleccionada = null)
        {
            var areas = await _context.Areas
                .Where(a => a.Activo)
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            ViewBag.Areas = new SelectList(areas, "Id", "Nombre", seleccionada);
        }
    }
}