namespace Control_Almuerzos.ViewModels
{
    public class AnaliticaIaViewModel
    {
        public DateTime FechaAnalisis { get; set; } = DateTime.Today;
        public int RegistrosHoy { get; set; }
        public int PromedioDiario30Dias { get; set; }
        public int ProyeccionHoy { get; set; }
        public int ProyeccionAlmuerzoCompleto { get; set; }
        public int ProyeccionSoloSegundo { get; set; }
        public string DiaSemana { get; set; } = string.Empty;
        public string Recomendacion { get; set; } = string.Empty;
        public List<SerieDiaIa> SerieUltimosDias { get; set; } = new();
        public List<ResumenTipoIa> ResumenPorTipo { get; set; } = new();
    }

    public class SerieDiaIa
    {
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
    }

    public class ResumenTipoIa
    {
        public string TipoAlmuerzo { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}
