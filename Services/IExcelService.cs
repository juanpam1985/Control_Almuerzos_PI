using Control_Almuerzos.ViewModels;

namespace Control_Almuerzos.Services
{
    public interface IExcelService
    {
        byte[] GenerarReporteMatriz(ReporteViewModel reporte);
    }
}
