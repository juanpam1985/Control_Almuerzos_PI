using Control_Almuerzos.Data;
using Control_Almuerzos.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Control_Almuerzos.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

            var totalHoy = await _context.RegistrosAlmuerzo
                .CountAsync(r => r.FechaRegistro == hoy && r.Estado == "ACTIVO");

            var totalCompletoHoy = await _context.RegistrosAlmuerzo
                .CountAsync(r => r.FechaRegistro == hoy && r.TipoAlmuerzo == "Almuerzo completo" && r.Estado == "ACTIVO");

            var totalSegundoHoy = await _context.RegistrosAlmuerzo
                .CountAsync(r => r.FechaRegistro == hoy && r.TipoAlmuerzo == "Solo segundo" && r.Estado == "ACTIVO");

            var totalMes = await _context.RegistrosAlmuerzo
                .CountAsync(r => r.FechaRegistro >= inicioMes && r.FechaRegistro <= hoy && r.Estado == "ACTIVO");

            var ultimos = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .Where(r => r.Estado == "ACTIVO")
                .OrderByDescending(r => r.FechaHoraRegistro)
                .Take(10)
                .ToListAsync();

            var porArea = await _context.RegistrosAlmuerzo
                .Include(r => r.Empleado)
                .ThenInclude(e => e.Area)
                .Where(r => r.FechaRegistro == hoy && r.Estado == "ACTIVO")
                .GroupBy(r => r.Empleado.Area.Nombre)
                .Select(g => new DashboardAreaItem
                {
                    Area = g.Key,
                    Total = g.Count()
                })
                .OrderByDescending(x => x.Total)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalAlmuerzosHoy = totalHoy,
                TotalCompletoHoy = totalCompletoHoy,
                TotalSoloSegundoHoy = totalSegundoHoy,
                TotalMes = totalMes,
                UltimosRegistros = ultimos,
                TotalesPorArea = porArea
            };

            return View(viewModel);
        }
    }
}