using Control_Almuerzos.Models;

namespace Control_Almuerzos.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalAlmuerzosHoy { get; set; }
        public int TotalCompletoHoy { get; set; }
        public int TotalSoloSegundoHoy { get; set; }
        public int TotalMes { get; set; }

        public List<RegistroAlmuerzo> UltimosRegistros { get; set; } = new();
        public List<DashboardAreaItem> TotalesPorArea { get; set; } = new();
    }

    public class DashboardAreaItem
    {
        public string Area { get; set; } = string.Empty;
        public int Total { get; set; }
    }
}