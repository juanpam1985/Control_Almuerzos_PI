using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [StringLength(80)]
        [Display(Name = "Usuario")]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave es obligatoria.")]
        [StringLength(300)]
        [Display(Name = "Clave cifrada")]
        public string ClaveHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol es obligatorio.")]
        [StringLength(50)]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Administrador";

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Display(Name = "Intentos fallidos")]
        public int IntentosFallidos { get; set; } = 0;

        [Display(Name = "Bloqueado hasta")]
        public DateTime? BloqueadoHasta { get; set; }

        [Display(Name = "Último acceso")]
        public DateTime? UltimoAcceso { get; set; }

        [Display(Name = "Debe cambiar clave")]
        public bool DebeCambiarClave { get; set; } = false;

        [Display(Name = "Fecha de creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
