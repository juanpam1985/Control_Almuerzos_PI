using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [Display(Name = "Usuario")]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Clave")]
        public string Clave { get; set; } = string.Empty;

        public string? Mensaje { get; set; }
    }
}