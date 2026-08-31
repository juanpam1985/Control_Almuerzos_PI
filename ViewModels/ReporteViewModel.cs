using System.Globalization;
using Control_Almuerzos.Models;

namespace Control_Almuerzos.ViewModels
{
    public class ReporteViewModel
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? AreaId { get; set; }
        public string? TipoAlmuerzo { get; set; }
        public string? Empleado { get; set; }

        public List<DateTime> DiasReporte { get; set; } = new();
        public List<ReporteEmpleadoFilaViewModel> Filas { get; set; } = new();
        public List<ReporteResumenMesViewModel> ResumenMensual { get; set; } = new();

        public List<RegistroAlmuerzo> Registros { get; set; } = new();

        public int TotalGeneral { get; set; }
        public int TotalCompleto { get; set; }
        public int TotalSoloSegundo { get; set; }
    }

    public class ReporteResumenMesViewModel
    {
        public DateTime Mes { get; set; }
        public string MesTexto => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(Mes.ToString("MMMM yyyy", new CultureInfo("es-EC")));

        public int NormalCompleto { get; set; }
        public int NormalSoloSegundo { get; set; }
        public int NormalTotal => NormalCompleto + NormalSoloSegundo;

        public int FinSemanaCompleto { get; set; }
        public int FinSemanaSoloSegundo { get; set; }
        public int FinSemanaTotal => FinSemanaCompleto + FinSemanaSoloSegundo;

        public int FeriadoCompleto { get; set; }
        public int FeriadoSoloSegundo { get; set; }
        public int FeriadoTotal => FeriadoCompleto + FeriadoSoloSegundo;

        public int TotalCompleto => NormalCompleto + FinSemanaCompleto + FeriadoCompleto;
        public int TotalSoloSegundo => NormalSoloSegundo + FinSemanaSoloSegundo + FeriadoSoloSegundo;
        public int TotalGeneral => TotalCompleto + TotalSoloSegundo;
    }

    public class ReporteEmpleadoFilaViewModel
    {
        public int EmpleadoId { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;

        public List<ReporteDiaCeldaViewModel> Dias { get; set; } = new();

        // Totales por clasificación de día para cada empleado.
        // Si una fecha está registrada como feriado, se contabiliza como Feriado
        // aunque corresponda a sábado o domingo, evitando duplicidades.
        public int NormalCompleto => Dias.Where(d => d.ClasificacionDia == "Normal").Sum(d => d.Completo);
        public int NormalSoloSegundo => Dias.Where(d => d.ClasificacionDia == "Normal").Sum(d => d.SoloSegundo);
        public int NormalTotal => NormalCompleto + NormalSoloSegundo;

        public int FinSemanaCompleto => Dias.Where(d => d.ClasificacionDia == "Sábado/Domingo").Sum(d => d.Completo);
        public int FinSemanaSoloSegundo => Dias.Where(d => d.ClasificacionDia == "Sábado/Domingo").Sum(d => d.SoloSegundo);
        public int FinSemanaTotal => FinSemanaCompleto + FinSemanaSoloSegundo;

        public int FeriadoCompleto => Dias.Where(d => d.ClasificacionDia == "Feriado").Sum(d => d.Completo);
        public int FeriadoSoloSegundo => Dias.Where(d => d.ClasificacionDia == "Feriado").Sum(d => d.SoloSegundo);
        public int FeriadoTotal => FeriadoCompleto + FeriadoSoloSegundo;

        public int TotalCompleto { get; set; }
        public int TotalSoloSegundo { get; set; }
        public int TotalGeneral => TotalCompleto + TotalSoloSegundo;
    }

    public class ReporteDiaCeldaViewModel
    {
        public DateTime Fecha { get; set; }
        public string Texto { get; set; } = string.Empty;
        public int Completo { get; set; }
        public int SoloSegundo { get; set; }
        public string ClasificacionDia { get; set; } = "Normal";
        public string? DescripcionFeriado { get; set; }
    }
}
