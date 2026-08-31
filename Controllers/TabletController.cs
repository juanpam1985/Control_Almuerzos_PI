using Control_Almuerzos.Data;
using Control_Almuerzos.Models;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    public class TabletController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string CODIGO_LIBRE = "4288";

        public TabletController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new TabletBusquedaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuscarEmpleado(TabletBusquedaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var codigo = model.Codigo?.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                model.Mensaje = "Debe ingresar un código.";
                return View("Index", model);
            }

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(e => e.Codigo == codigo);

            if (empleado == null)
            {
                model.Mensaje = "No se encontró un empleado con ese código.";
                return View("Index", model);
            }

            if (!empleado.Activo)
            {
                model.Mensaje = "El empleado está inactivo y no puede registrar almuerzo.";
                return View("Index", model);
            }

            var hoy = DateTime.Today;

            bool esCodigoLibre = string.Equals(
                empleado.Codigo?.Trim(),
                CODIGO_LIBRE,
                StringComparison.OrdinalIgnoreCase
            );

            var registroHoy = await _context.RegistrosAlmuerzo
                .Where(r =>
                    r.EmpleadoId == empleado.Id &&
                    r.FechaRegistro == hoy &&
                    r.Estado == "ACTIVO")
                .OrderByDescending(r => r.FechaHoraRegistro)
                .FirstOrDefaultAsync();

            bool yaRegistrado = registroHoy != null;

            if (yaRegistrado && !esCodigoLibre)
            {
                return RedirectToAction(nameof(YaRegistro), new { empleadoId = empleado.Id });
            }

            var vm = new TabletConfirmacionViewModel
            {
                Empleado = empleado,
                YaRegistradoHoy = yaRegistrado,
                Mensaje = null
            };

            return View("Confirmar", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(TabletConfirmacionViewModel model, int empleadoId)
        {
            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(e => e.Id == empleadoId);

            if (empleado == null)
            {
                return RedirectToAction(nameof(ErrorRegistro), new { mensaje = "Empleado no encontrado." });
            }

            if (!empleado.Activo)
            {
                return RedirectToAction(nameof(ErrorRegistro), new { mensaje = "El empleado está inactivo." });
            }

            if (string.IsNullOrWhiteSpace(model.TipoAlmuerzo))
            {
                var vmError = new TabletConfirmacionViewModel
                {
                    Empleado = empleado,
                    TipoAlmuerzo = model.TipoAlmuerzo,
                    YaRegistradoHoy = false,
                    Mensaje = "Debe seleccionar un tipo de almuerzo."
                };

                return View("Confirmar", vmError);
            }

            if (model.TipoAlmuerzo != "Almuerzo completo" && model.TipoAlmuerzo != "Solo segundo")
            {
                var vmError = new TabletConfirmacionViewModel
                {
                    Empleado = empleado,
                    TipoAlmuerzo = model.TipoAlmuerzo,
                    YaRegistradoHoy = false,
                    Mensaje = "El tipo de almuerzo no es válido."
                };

                return View("Confirmar", vmError);
            }

            var hoy = DateTime.Today;
            var ahora = DateTime.Now;

            bool esCodigoLibre = string.Equals(
                empleado.Codigo?.Trim(),
                CODIGO_LIBRE,
                StringComparison.OrdinalIgnoreCase
            );

            var registroHoy = await _context.RegistrosAlmuerzo
                .Where(r =>
                    r.EmpleadoId == empleado.Id &&
                    r.FechaRegistro == hoy &&
                    r.Estado == "ACTIVO")
                .OrderByDescending(r => r.FechaHoraRegistro)
                .FirstOrDefaultAsync();

            bool yaRegistrado = registroHoy != null;

            if (yaRegistrado && !esCodigoLibre)
            {
                return RedirectToAction(nameof(YaRegistro), new { empleadoId = empleado.Id });
            }

            var registro = new RegistroAlmuerzo
            {
                EmpleadoId = empleado.Id,
                TipoAlmuerzo = model.TipoAlmuerzo,
                FechaRegistro = hoy,
                HoraRegistro = ahora.TimeOfDay,
                FechaHoraRegistro = ahora,
                OrigenRegistro = "Tablet",
                UsuarioRegistro = "Público",
                Impreso = false,
                Estado = "ACTIVO",
                Observacion = null
            };

            _context.RegistrosAlmuerzo.Add(registro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Exito), new { id = registro.Id });
        }

        [HttpGet]
        public async Task<IActionResult> YaRegistro(int empleadoId)
        {
            var hoy = DateTime.Today;

            var registro = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .Where(r =>
                    r.EmpleadoId == empleadoId &&
                    r.FechaRegistro == hoy &&
                    r.Estado == "ACTIVO")
                .OrderByDescending(r => r.FechaHoraRegistro)
                .FirstOrDefaultAsync();

            if (registro == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View("YaRegistro", registro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reimprimir(int id)
        {
            var registro = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.Estado == "ACTIVO");

            if (registro == null)
            {
                return RedirectToAction(nameof(ErrorRegistro), new { mensaje = "No se encontró el registro para reimprimir." });
            }

            return RedirectToAction(nameof(Exito), new { id = registro.Id, reimpresion = true });
        }

        [HttpGet]
        public async Task<IActionResult> Exito(int id, bool reimpresion = false)
        {
            var registro = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (registro == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EsReimpresion = reimpresion;

            if (!registro.Impreso)
            {
                registro.Impreso = true;
                _context.Update(registro);
                await _context.SaveChangesAsync();
            }

            return View(registro);
        }

        [HttpGet]
        public IActionResult ErrorRegistro(string mensaje)
        {
            ViewBag.Mensaje = mensaje;
            return View();
        }
    }
}