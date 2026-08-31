using Control_Almuerzos.Data;
using Control_Almuerzos.Services;
using Control_Almuerzos.Models;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IExcelService _excelService;

        public ReportesController(ApplicationDbContext context, IExcelService excelService)
        {
            _context = context;
            _excelService = excelService;
        }

        public async Task<IActionResult> Index(DateTime? fechaDesde, DateTime? fechaHasta, int? areaId, string? tipoAlmuerzo, string? empleado)
        {
            var vm = await ConstruirReporte(fechaDesde, fechaHasta, areaId, tipoAlmuerzo, empleado);
            await CargarAreas(vm.AreaId);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(DateTime? fechaDesde, DateTime? fechaHasta, int? areaId, string? tipoAlmuerzo, string? empleado)
        {
            var vm = await ConstruirReporte(fechaDesde, fechaHasta, areaId, tipoAlmuerzo, empleado);
            var contenido = _excelService.GenerarReporteMatriz(vm);
            var nombreArchivo = $"Reporte_Almuerzos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(
                contenido,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                nombreArchivo
            );
        }

        private async Task<ReporteViewModel> ConstruirReporte(DateTime? fechaDesde, DateTime? fechaHasta, int? areaId, string? tipoAlmuerzo, string? empleado)
        {
            var hoy = DateTime.Today;

            if (!fechaDesde.HasValue && !fechaHasta.HasValue)
            {
                fechaDesde = new DateTime(hoy.Year, hoy.Month, 1);
                fechaHasta = hoy;
            }
            else if (fechaDesde.HasValue && !fechaHasta.HasValue)
            {
                fechaDesde = fechaDesde.Value.Date;
                fechaHasta = hoy;
            }
            else if (!fechaDesde.HasValue && fechaHasta.HasValue)
            {
                fechaHasta = fechaHasta.Value.Date;
                fechaDesde = new DateTime(fechaHasta.Value.Year, fechaHasta.Value.Month, 1);
            }
            else
            {
                fechaDesde = fechaDesde!.Value.Date;
                fechaHasta = fechaHasta!.Value.Date;
            }

            if (fechaHasta.Value.Date < fechaDesde.Value.Date)
            {
                (fechaDesde, fechaHasta) = (fechaHasta, fechaDesde);
            }

            var desde = fechaDesde.Value.Date;
            var hasta = fechaHasta.Value.Date;
            var hastaExclusivo = hasta.AddDays(1);

            var query = _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .Where(r => r.Estado == "ACTIVO")
                .Where(r => r.FechaRegistro >= desde && r.FechaRegistro < hastaExclusivo)
                .AsQueryable();

            if (areaId.HasValue && areaId.Value > 0)
            {
                query = query.Where(r => r.Empleado.AreaId == areaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(tipoAlmuerzo))
            {
                var tipoFiltro = tipoAlmuerzo.Trim();
                query = query.Where(r => r.TipoAlmuerzo == tipoFiltro);
                tipoAlmuerzo = tipoFiltro;
            }

            if (!string.IsNullOrWhiteSpace(empleado))
            {
                var texto = empleado.Trim();
                query = query.Where(r =>
                    r.Empleado.Codigo.Contains(texto) ||
                    r.Empleado.Nombres.Contains(texto) ||
                    r.Empleado.Apellidos.Contains(texto) ||
                    (r.Empleado.Cedula != null && r.Empleado.Cedula.Contains(texto))
                );
                empleado = texto;
            }

            var registros = await query
                .OrderBy(r => r.Empleado.Apellidos)
                .ThenBy(r => r.Empleado.Nombres)
                .ThenBy(r => r.FechaRegistro)
                .ThenBy(r => r.HoraRegistro)
                .ToListAsync();

            var feriados = await _context.Feriados
                .Where(f => f.Activo && f.Fecha >= desde && f.Fecha <= hasta)
                .OrderBy(f => f.Fecha)
                .ToListAsync();

            var feriadosPorFecha = feriados
                .GroupBy(f => f.Fecha.Date)
                .ToDictionary(g => g.Key, g => g.First().Descripcion);

            var diasReporte = new List<DateTime>();
            for (var dia = desde; dia <= hasta; dia = dia.AddDays(1))
            {
                diasReporte.Add(dia);
            }

            var filas = registros
                .Where(r => r.Empleado != null)
                .GroupBy(r => r.EmpleadoId)
                .Select(grupo =>
                {
                    var empleadoBase = grupo.First().Empleado;
                    var registrosEmpleado = grupo.ToList();

                    var fila = new ReporteEmpleadoFilaViewModel
                    {
                        EmpleadoId = empleadoBase.Id,
                        Cedula = empleadoBase.Cedula ?? string.Empty,
                        Apellidos = empleadoBase.Apellidos ?? string.Empty,
                        Nombres = empleadoBase.Nombres ?? string.Empty,
                        Area = empleadoBase.Area?.Nombre ?? string.Empty,
                        TotalCompleto = registrosEmpleado.Count(r => EsCompleto(r.TipoAlmuerzo)),
                        TotalSoloSegundo = registrosEmpleado.Count(r => EsSoloSegundo(r.TipoAlmuerzo))
                    };

                    foreach (var dia in diasReporte)
                    {
                        var registrosDia = registrosEmpleado
                            .Where(r => r.FechaRegistro.Date == dia.Date)
                            .OrderBy(r => r.HoraRegistro)
                            .ToList();

                        var completos = registrosDia.Count(r => EsCompleto(r.TipoAlmuerzo));
                        var segundos = registrosDia.Count(r => EsSoloSegundo(r.TipoAlmuerzo));
                        var clasificacion = ClasificarDia(dia, feriadosPorFecha);

                        fila.Dias.Add(new ReporteDiaCeldaViewModel
                        {
                            Fecha = dia,
                            Completo = completos,
                            SoloSegundo = segundos,
                            Texto = FormatearTipoDia(completos, segundos),
                            ClasificacionDia = clasificacion,
                            DescripcionFeriado = feriadosPorFecha.TryGetValue(dia.Date, out var descripcion) ? descripcion : null
                        });
                    }

                    return fila;
                })
                .OrderBy(f => f.Apellidos)
                .ThenBy(f => f.Nombres)
                .ToList();

            var resumenMensual = ConstruirResumenMensual(desde, hasta, registros, feriadosPorFecha);

            return new ReporteViewModel
            {
                FechaDesde = desde,
                FechaHasta = hasta,
                AreaId = areaId,
                TipoAlmuerzo = tipoAlmuerzo,
                Empleado = empleado,
                DiasReporte = diasReporte,
                Filas = filas,
                ResumenMensual = resumenMensual,
                Registros = registros,
                TotalGeneral = registros.Count,
                TotalCompleto = registros.Count(r => EsCompleto(r.TipoAlmuerzo)),
                TotalSoloSegundo = registros.Count(r => EsSoloSegundo(r.TipoAlmuerzo))
            };
        }

        private static List<ReporteResumenMesViewModel> ConstruirResumenMensual(
            DateTime desde,
            DateTime hasta,
            List<RegistroAlmuerzo> registros,
            Dictionary<DateTime, string> feriadosPorFecha)
        {
            var resultado = new List<ReporteResumenMesViewModel>();
            var mesActual = new DateTime(desde.Year, desde.Month, 1);
            var ultimoMes = new DateTime(hasta.Year, hasta.Month, 1);

            while (mesActual <= ultimoMes)
            {
                var siguienteMes = mesActual.AddMonths(1);
                var registrosMes = registros
                    .Where(r => r.FechaRegistro >= mesActual && r.FechaRegistro < siguienteMes)
                    .ToList();

                var item = new ReporteResumenMesViewModel { Mes = mesActual };

                foreach (var registro in registrosMes)
                {
                    var clasificacion = ClasificarDia(registro.FechaRegistro.Date, feriadosPorFecha);
                    var completo = EsCompleto(registro.TipoAlmuerzo);
                    var segundo = EsSoloSegundo(registro.TipoAlmuerzo);

                    if (clasificacion == "Feriado")
                    {
                        if (completo) item.FeriadoCompleto++;
                        if (segundo) item.FeriadoSoloSegundo++;
                    }
                    else if (clasificacion == "Sábado/Domingo")
                    {
                        if (completo) item.FinSemanaCompleto++;
                        if (segundo) item.FinSemanaSoloSegundo++;
                    }
                    else
                    {
                        if (completo) item.NormalCompleto++;
                        if (segundo) item.NormalSoloSegundo++;
                    }
                }

                resultado.Add(item);
                mesActual = siguienteMes;
            }

            return resultado;
        }

        private static string ClasificarDia(DateTime fecha, Dictionary<DateTime, string> feriadosPorFecha)
        {
            if (feriadosPorFecha.ContainsKey(fecha.Date))
            {
                return "Feriado";
            }

            return fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday
                ? "Sábado/Domingo"
                : "Normal";
        }

        private static bool EsCompleto(string? tipo)
        {
            return !string.IsNullOrWhiteSpace(tipo) &&
                   tipo.Trim().ToUpperInvariant().Contains("COMPLETO");
        }

        private static bool EsSoloSegundo(string? tipo)
        {
            return !string.IsNullOrWhiteSpace(tipo) &&
                   tipo.Trim().ToUpperInvariant().Contains("SEGUNDO");
        }

        private static string FormatearTipoDia(int completos, int segundos)
        {
            var partes = new List<string>();

            if (completos > 0)
            {
                partes.Add(completos == 1 ? "COMPLETO" : $"COMPLETO ({completos})");
            }

            if (segundos > 0)
            {
                partes.Add(segundos == 1 ? "SEGUNDO" : $"SEGUNDO ({segundos})");
            }

            return string.Join(" / ", partes);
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
