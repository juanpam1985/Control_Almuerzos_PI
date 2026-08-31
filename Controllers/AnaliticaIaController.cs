using Control_Almuerzos.Data;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class AnaliticaIaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnaliticaIaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var desde = hoy.AddDays(-30);

            var registros = await _context.RegistrosAlmuerzo
                .Where(r => r.Estado == "ACTIVO" && r.FechaRegistro >= desde && r.FechaRegistro <= hoy)
                .ToListAsync();

            var serie = registros
                .GroupBy(r => r.FechaRegistro.Date)
                .Select(g => new SerieDiaIa { Fecha = g.Key, Cantidad = g.Count() })
                .OrderBy(x => x.Fecha)
                .ToList();

            var resumenTipo = registros
                .GroupBy(r => r.TipoAlmuerzo)
                .Select(g => new ResumenTipoIa { TipoAlmuerzo = g.Key, Cantidad = g.Count() })
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            var mismoDiaSemana = registros
                .Where(r => r.FechaRegistro.DayOfWeek == hoy.DayOfWeek && r.FechaRegistro.Date < hoy)
                .GroupBy(r => r.FechaRegistro.Date)
                .Select(g => g.Count())
                .ToList();

            var cantidadesUltimosDias = serie.Select(x => x.Cantidad).ToList();
            int promedioGeneral = cantidadesUltimosDias.Any()
                ? (int)Math.Round(cantidadesUltimosDias.Average(), MidpointRounding.AwayFromZero)
                : 0;

            int promedioMismoDia = mismoDiaSemana.Any()
                ? (int)Math.Round(mismoDiaSemana.Average(), MidpointRounding.AwayFromZero)
                : promedioGeneral;

            int registrosHoy = registros.Count(r => r.FechaRegistro.Date == hoy);
            int proyeccionHoy = Math.Max(registrosHoy, (int)Math.Round((promedioGeneral * 0.45) + (promedioMismoDia * 0.55), MidpointRounding.AwayFromZero));

            int totalTipos = resumenTipo.Sum(x => x.Cantidad);
            double porcCompleto = totalTipos > 0
                ? resumenTipo.Where(x => x.TipoAlmuerzo == "Almuerzo completo").Sum(x => x.Cantidad) / (double)totalTipos
                : 0.75;

            int proyCompleto = (int)Math.Round(proyeccionHoy * porcCompleto, MidpointRounding.AwayFromZero);
            int proySegundo = Math.Max(0, proyeccionHoy - proyCompleto);

            string recomendacion = ConstruirRecomendacion(registrosHoy, proyeccionHoy, promedioGeneral);

            var vm = new AnaliticaIaViewModel
            {
                FechaAnalisis = hoy,
                RegistrosHoy = registrosHoy,
                PromedioDiario30Dias = promedioGeneral,
                ProyeccionHoy = proyeccionHoy,
                ProyeccionAlmuerzoCompleto = proyCompleto,
                ProyeccionSoloSegundo = proySegundo,
                DiaSemana = hoy.ToString("dddd"),
                Recomendacion = recomendacion,
                SerieUltimosDias = serie,
                ResumenPorTipo = resumenTipo
            };

            return View(vm);
        }

        private static string ConstruirRecomendacion(int registrosHoy, int proyeccionHoy, int promedioGeneral)
        {
            if (proyeccionHoy == 0)
            {
                return "Aún no existe información suficiente. Registre datos durante varios días para mejorar la predicción.";
            }

            if (registrosHoy >= proyeccionHoy)
            {
                return "La demanda del día ya alcanzó o superó la proyección. Conviene revisar disponibilidad antes de autorizar registros adicionales.";
            }

            if (proyeccionHoy > promedioGeneral * 1.20)
            {
                return "La proyección está por encima del promedio. Se recomienda anticipar producción y validar cupos con cocina o proveedor.";
            }

            return "La demanda estimada está dentro de un comportamiento normal. Mantener seguimiento y usar el reporte para planificación diaria.";
        }
    }
}
