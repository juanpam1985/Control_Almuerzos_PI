using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Control_Almuerzos.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(150)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(150)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Cedula { get; set; }

        [Required(ErrorMessage = "El área es obligatoria.")]
        public int AreaId { get; set; }

        [StringLength(150)]
        public string? Cargo { get; set; }

        [StringLength(300)]
        public string? FotoRuta { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [NotMapped]
        public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

        public virtual Area Area { get; set; } = null!;
        public virtual ICollection<RegistroAlmuerzo> RegistrosAlmuerzo { get; set; } = new List<RegistroAlmuerzo>();
    }
}