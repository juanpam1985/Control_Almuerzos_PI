using System.ComponentModel.DataAnnotations;
using Control_Almuerzos.Models;

namespace Control_Almuerzos.ViewModels
{
    public class RegistroManualViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un empleado.")]
        [Display(Name = "Empleado")]
        public int EmpleadoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de almuerzo.")]
        [Display(Name = "Tipo de almuerzo")]
        public string TipoAlmuerzo { get; set; } = "Almuerzo completo";

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La hora es obligatoria.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora")]
        public TimeSpan HoraRegistro { get; set; } = DateTime.Now.TimeOfDay;

        [StringLength(300)]
        [Display(Name = "Observación")]
        public string? Observacion { get; set; }

        public List<Empleado> Empleados { get; set; } = new();
    }
}
