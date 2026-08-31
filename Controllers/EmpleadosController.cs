using ClosedXML.Excel;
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
    public class EmpleadosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public EmpleadosController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(string? buscar, int? areaId, string? estado)
        {
            var query = _context.Empleados
                .Include(e => e.Area)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                query = query.Where(e =>
                    e.Codigo.Contains(buscar) ||
                    e.Nombres.Contains(buscar) ||
                    e.Apellidos.Contains(buscar));
            }

            if (areaId.HasValue && areaId.Value > 0)
            {
                query = query.Where(e => e.AreaId == areaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(estado))
            {
                if (estado == "activos")
                {
                    query = query.Where(e => e.Activo);
                }
                else if (estado == "inactivos")
                {
                    query = query.Where(e => !e.Activo);
                }
            }

            var lista = await query
                .OrderBy(e => e.Nombres)
                .ThenBy(e => e.Apellidos)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.AreaId = areaId;
            ViewBag.Estado = estado;

            await CargarAreas(areaId);

            return View(lista ?? new List<Empleado>());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empleado == null)
                return NotFound();

            return View(empleado);
        }

        public async Task<IActionResult> Create()
        {
            await CargarAreas();

            var empleado = new Empleado
            {
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            return View(empleado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleado empleado, IFormFile? fotoArchivo)
        {
            LimpiarValidacionesEmpleado();

            empleado.Codigo = empleado.Codigo?.Trim();
            empleado.Nombres = empleado.Nombres?.Trim();
            empleado.Apellidos = empleado.Apellidos?.Trim();
            empleado.Cedula = string.IsNullOrWhiteSpace(empleado.Cedula) ? null : empleado.Cedula.Trim();
            empleado.Cargo = string.IsNullOrWhiteSpace(empleado.Cargo) ? null : empleado.Cargo.Trim();

            if (string.IsNullOrWhiteSpace(empleado.Codigo))
            {
                ModelState.AddModelError("Codigo", "Debe ingresar el código.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Nombres))
            {
                ModelState.AddModelError("Nombres", "Debe ingresar los nombres.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Apellidos))
            {
                ModelState.AddModelError("Apellidos", "Debe ingresar los apellidos.");
            }

            if (empleado.AreaId <= 0)
            {
                ModelState.AddModelError("AreaId", "Debe seleccionar un área.");
            }

            if (!string.IsNullOrWhiteSpace(empleado.Codigo))
            {
                bool existeCodigo = await _context.Empleados
                    .AnyAsync(e => e.Codigo == empleado.Codigo);

                if (existeCodigo)
                {
                    ModelState.AddModelError("Codigo", "Ya existe un empleado con ese código.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CargarAreas(empleado.AreaId);
                return View(empleado);
            }

            empleado.FechaCreacion = DateTime.Now;

            if (fotoArchivo != null && fotoArchivo.Length > 0)
            {
                try
                {
                    empleado.FotoRuta = await GuardarFoto(fotoArchivo);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    await CargarAreas(empleado.AreaId);
                    return View(empleado);
                }
            }
            else
            {
                empleado.FotoRuta = null;
            }

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            TempData["OK"] = "Empleado creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var empleado = await _context.Empleados.FindAsync(id);

            if (empleado == null)
                return NotFound();

            await CargarAreas(empleado.AreaId);
            return View(empleado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empleado empleado, IFormFile? fotoArchivo)
        {
            if (id != empleado.Id)
                return NotFound();

            LimpiarValidacionesEmpleado();

            empleado.Codigo = empleado.Codigo?.Trim();
            empleado.Nombres = empleado.Nombres?.Trim();
            empleado.Apellidos = empleado.Apellidos?.Trim();
            empleado.Cedula = string.IsNullOrWhiteSpace(empleado.Cedula) ? null : empleado.Cedula.Trim();
            empleado.Cargo = string.IsNullOrWhiteSpace(empleado.Cargo) ? null : empleado.Cargo.Trim();

            if (string.IsNullOrWhiteSpace(empleado.Codigo))
            {
                ModelState.AddModelError("Codigo", "Debe ingresar el código.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Nombres))
            {
                ModelState.AddModelError("Nombres", "Debe ingresar los nombres.");
            }

            if (string.IsNullOrWhiteSpace(empleado.Apellidos))
            {
                ModelState.AddModelError("Apellidos", "Debe ingresar los apellidos.");
            }

            if (empleado.AreaId <= 0)
            {
                ModelState.AddModelError("AreaId", "Debe seleccionar un área.");
            }

            if (!string.IsNullOrWhiteSpace(empleado.Codigo))
            {
                bool existeCodigo = await _context.Empleados
                    .AnyAsync(e => e.Codigo == empleado.Codigo && e.Id != empleado.Id);

                if (existeCodigo)
                {
                    ModelState.AddModelError("Codigo", "Ya existe otro empleado con ese código.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CargarAreas(empleado.AreaId);
                return View(empleado);
            }

            try
            {
                var empleadoDb = await _context.Empleados
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (empleadoDb == null)
                    return NotFound();

                empleadoDb.Codigo = empleado.Codigo;
                empleadoDb.Nombres = empleado.Nombres;
                empleadoDb.Apellidos = empleado.Apellidos;
                empleadoDb.Cedula = empleado.Cedula;
                empleadoDb.AreaId = empleado.AreaId;
                empleadoDb.Cargo = empleado.Cargo;
                empleadoDb.Activo = empleado.Activo;

                if (fotoArchivo != null && fotoArchivo.Length > 0)
                {
                    try
                    {
                        empleadoDb.FotoRuta = await GuardarFoto(fotoArchivo);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                        await CargarAreas(empleado.AreaId);
                        return View(empleado);
                    }
                }

                _context.Update(empleadoDb);
                await _context.SaveChangesAsync();

                TempData["OK"] = "Empleado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(empleado.Id))
                    return NotFound();

                throw;
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var empleado = await _context.Empleados
                .Include(e => e.Area)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empleado == null)
                return NotFound();

            return View(empleado);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);

            if (empleado == null)
                return RedirectToAction(nameof(Index));

            empleado.Activo = false;

            _context.Update(empleado);
            await _context.SaveChangesAsync();

            TempData["OK"] = "Empleado desactivado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CargaMasiva()
        {
            return View(new EmpleadoCargaMasivaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CargaMasiva(EmpleadoCargaMasivaViewModel model)
        {
            if (model.ArchivoExcel == null || model.ArchivoExcel.Length == 0)
            {
                ModelState.AddModelError("ArchivoExcel", "Debe seleccionar un archivo Excel.");
                return View(model);
            }

            var extension = Path.GetExtension(model.ArchivoExcel.FileName).ToLowerInvariant();

            if (extension != ".xlsx")
            {
                ModelState.AddModelError("ArchivoExcel", "Solo se permite archivos .xlsx");
                return View(model);
            }

            using var stream = new MemoryStream();
            await model.ArchivoExcel.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.First();

            var ultimaFila = worksheet.LastRowUsed()?.RowNumber() ?? 0;

            int insertados = 0;
            int actualizados = 0;
            int omitidos = 0;
            var errores = new List<string>();

            for (int fila = 2; fila <= ultimaFila; fila++)
            {
                try
                {
                    var codigo = worksheet.Cell(fila, 1).GetString().Trim();
                    var nombres = worksheet.Cell(fila, 2).GetString().Trim();
                    var apellidos = worksheet.Cell(fila, 3).GetString().Trim();
                    var cedula = worksheet.Cell(fila, 4).GetString().Trim();
                    var areaNombre = worksheet.Cell(fila, 5).GetString().Trim();
                    var cargo = worksheet.Cell(fila, 6).GetString().Trim();
                    var activoTexto = worksheet.Cell(fila, 7).GetString().Trim();

                    if (string.IsNullOrWhiteSpace(codigo) ||
                        string.IsNullOrWhiteSpace(nombres) ||
                        string.IsNullOrWhiteSpace(apellidos) ||
                        string.IsNullOrWhiteSpace(areaNombre))
                    {
                        omitidos++;
                        errores.Add($"Fila {fila}: faltan datos obligatorios.");
                        continue;
                    }

                    var area = await _context.Areas
                        .FirstOrDefaultAsync(a => a.Nombre == areaNombre);

                    if (area == null)
                    {
                        omitidos++;
                        errores.Add($"Fila {fila}: el área '{areaNombre}' no existe.");
                        continue;
                    }

                    bool activo = true;

                    if (!string.IsNullOrWhiteSpace(activoTexto))
                    {
                        activo = activoTexto.Equals("true", StringComparison.OrdinalIgnoreCase)
                                 || activoTexto.Equals("1")
                                 || activoTexto.Equals("si", StringComparison.OrdinalIgnoreCase)
                                 || activoTexto.Equals("sí", StringComparison.OrdinalIgnoreCase)
                                 || activoTexto.Equals("activo", StringComparison.OrdinalIgnoreCase);
                    }

                    var empleadoDb = await _context.Empleados
                        .FirstOrDefaultAsync(e => e.Codigo == codigo);

                    if (empleadoDb == null)
                    {
                        var nuevo = new Empleado
                        {
                            Codigo = codigo,
                            Nombres = nombres,
                            Apellidos = apellidos,
                            Cedula = string.IsNullOrWhiteSpace(cedula) ? null : cedula,
                            AreaId = area.Id,
                            Cargo = string.IsNullOrWhiteSpace(cargo) ? null : cargo,
                            FotoRuta = null,
                            Activo = activo,
                            FechaCreacion = DateTime.Now
                        };

                        _context.Empleados.Add(nuevo);
                        insertados++;
                    }
                    else
                    {
                        empleadoDb.Nombres = nombres;
                        empleadoDb.Apellidos = apellidos;
                        empleadoDb.Cedula = string.IsNullOrWhiteSpace(cedula) ? null : cedula;
                        empleadoDb.AreaId = area.Id;
                        empleadoDb.Cargo = string.IsNullOrWhiteSpace(cargo) ? null : cargo;
                        empleadoDb.Activo = activo;

                        _context.Empleados.Update(empleadoDb);
                        actualizados++;
                    }
                }
                catch (Exception ex)
                {
                    omitidos++;
                    errores.Add($"Fila {fila}: {ex.Message}");
                }
            }

            await _context.SaveChangesAsync();

            model.TotalFilas = Math.Max(ultimaFila - 1, 0);
            model.Insertados = insertados;
            model.Actualizados = actualizados;
            model.Omitidos = omitidos;
            model.Errores = errores;

            if (insertados > 0 || actualizados > 0)
            {
                TempData["OK"] = $"Carga completada. Insertados: {insertados}, Actualizados: {actualizados}, Omitidos: {omitidos}.";
            }

            return View(model);
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.Id == id);
        }

        private async Task CargarAreas(int? seleccionada = null)
        {
            var areas = await _context.Areas
                .Where(a => a.Activo)
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            ViewBag.Areas = new SelectList(areas, "Id", "Nombre", seleccionada);
        }

        private void LimpiarValidacionesEmpleado()
        {
            ModelState.Remove("Area");
            ModelState.Remove("Area.Id");
            ModelState.Remove("Area.Nombre");
            ModelState.Remove("Area.Empleados");

            ModelState.Remove("FotoRuta");

            ModelState.Remove("RegistrosAlmuerzo");
            ModelState.Remove("RegistrosAlmuerzo.Empleado");

            ModelState.Remove("AuditoriaRegistros");
        }

        private async Task<string> GuardarFoto(IFormFile archivo)
        {
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensionesPermitidas.Contains(extension))
            {
                throw new Exception("Formato de imagen no permitido. Solo se aceptan JPG, JPEG, PNG o WEBP.");
            }

            var carpeta = Path.Combine(_environment.WebRootPath, "uploads", "empleados");

            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            return $"/uploads/empleados/{nombreArchivo}";
        }
    }
}