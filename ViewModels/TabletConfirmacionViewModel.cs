using Control_Almuerzos.Models;
using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.ViewModels
{
    public class TabletConfirmacionViewModel
    {
        public Empleado? Empleado { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de almuerzo.")]
        public string TipoAlmuerzo { get; set; } = string.Empty;

        public string? Mensaje { get; set; }
        public bool YaRegistradoHoy { get; set; }
    }
}