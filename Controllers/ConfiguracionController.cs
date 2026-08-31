using Control_Almuerzos.Data;
using Control_Almuerzos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class ConfiguracionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ConfiguracionController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var configuracion = await ObtenerOCrearConfiguracion();
            await CargarFeriados();
            return View(configuracion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Configuracion model, IFormFile? logoArchivo)
        {
            var configuracion = await _context.Configuraciones.FirstOrDefaultAsync();

            if (configuracion == null)
            {
                configuracion = new Configuracion();
                _context.Configuraciones.Add(configuracion);
            }

            if (!ModelState.IsValid)
            {
                await CargarFeriados();
                return View(model);
            }

            configuracion.NombreEmpresa = model.NombreEmpresa;
            configuracion.NombreImpresora = model.NombreImpresora;
            configuracion.PermitirDuplicadoDiario = model.PermitirDuplicadoDiario;
            configuracion.TextoEncabezadoTicket = model.TextoEncabezadoTicket;
            configuracion.TextoPieTicket = model.TextoPieTicket;
            configuracion.ImpresionAutomatica = model.ImpresionAutomatica;
            configuracion.CopiasTicket = model.CopiasTicket;
            configuracion.Activo = model.Activo;
            configuracion.FechaActualizacion = DateTime.Now;

            if (logoArchivo != null && logoArchivo.Length > 0)
            {
                try
                {
                    configuracion.LogoRuta = await GuardarLogo(logoArchivo);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    await CargarFeriados();
                    return View(model);
                }
            }
            else
            {
                configuracion.LogoRuta = model.LogoRuta;
            }

            await _context.SaveChangesAsync();

            TempData["OK"] = "Configuración actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarFeriado(DateTime? fecha, string? descripcion)
        {
            if (!fecha.HasValue)
            {
                TempData["ErrorFeriado"] = "Seleccione la fecha del feriado.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                TempData["ErrorFeriado"] = "Ingrese una descripción para el feriado.";
                return RedirectToAction(nameof(Index));
            }

            var fechaFeriado = fecha.Value.Date;
            var existe = await _context.Feriados.AnyAsync(f => f.Fecha == fechaFeriado);

            if (existe)
            {
                TempData["ErrorFeriado"] = "Ya existe un feriado registrado para esa fecha.";
                return RedirectToAction(nameof(Index));
            }

            _context.Feriados.Add(new Feriado
            {
                Fecha = fechaFeriado,
                Descripcion = descripcion.Trim(),
                Activo = true,
                FechaCreacion = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["OKFeriado"] = "Feriado agregado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarFeriado(int id)
        {
            var feriado = await _context.Feriados.FindAsync(id);
            if (feriado != null)
            {
                _context.Feriados.Remove(feriado);
                await _context.SaveChangesAsync();
                TempData["OKFeriado"] = "Feriado eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<Configuracion> ObtenerOCrearConfiguracion()
        {
            var configuracion = await _context.Configuraciones.FirstOrDefaultAsync();

            if (configuracion != null)
            {
                return configuracion;
            }

            configuracion = new Configuracion
            {
                NombreEmpresa = "Grafitext",
                LogoRuta = "/images/logo.png",
                PermitirDuplicadoDiario = false,
                TextoEncabezadoTicket = "Grafitext - Ticket de Almuerzo",
                TextoPieTicket = "Gracias. Presentar este ticket.",
                ImpresionAutomatica = true,
                CopiasTicket = 1,
                Activo = true,
                FechaActualizacion = DateTime.Now
            };

            _context.Configuraciones.Add(configuracion);
            await _context.SaveChangesAsync();
            return configuracion;
        }

        private async Task CargarFeriados()
        {
            ViewBag.Feriados = await _context.Feriados
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();
        }

        private async Task<string> GuardarLogo(IFormFile archivo)
        {
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg" };

            if (!extensionesPermitidas.Contains(extension))
            {
                throw new Exception("Formato de logo no permitido. Solo se aceptan JPG, JPEG, PNG, WEBP o SVG.");
            }

            var carpeta = Path.Combine(_environment.WebRootPath, "uploads", "logos");

            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            var nombreArchivo = $"logo_{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            using var stream = new FileStream(rutaCompleta, FileMode.Create);
            await archivo.CopyToAsync(stream);

            return $"/uploads/logos/{nombreArchivo}";
        }
    }
}
