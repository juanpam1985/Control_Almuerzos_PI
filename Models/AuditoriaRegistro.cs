using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.Models
{
    public class AuditoriaRegistro
    {
        public int Id { get; set; }

        [Required]
        public int RegistroAlmuerzoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Accion { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Usuario { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Observacion { get; set; }

        public virtual RegistroAlmuerzo RegistroAlmuerzo { get; set; } = null!;
    }
}