using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.Models
{
    public class RegistroAlmuerzo
    {
        public int Id { get; set; }

        [Required]
        public int EmpleadoId { get; set; }

        [Required]
        [StringLength(50)]
        public string TipoAlmuerzo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        [Required]
        public TimeSpan HoraRegistro { get; set; } = DateTime.Now.TimeOfDay;

        [Required]
        public DateTime FechaHoraRegistro { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string OrigenRegistro { get; set; } = "Tablet";

        [Required]
        [StringLength(100)]
        public string UsuarioRegistro { get; set; } = "Público";

        public bool Impreso { get; set; } = false;

        [StringLength(300)]
        public string? Observacion { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "ACTIVO";

        public virtual Empleado Empleado { get; set; } = null!;
    }
}