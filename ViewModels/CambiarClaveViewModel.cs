using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.ViewModels
{
    public class CambiarClaveViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La nueva clave es obligatoria.")]
        [Display(Name = "Nueva clave")]
        [DataType(DataType.Password)]
        public string NuevaClave { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmación es obligatoria.")]
        [Display(Name = "Confirmar clave")]
        [DataType(DataType.Password)]
        [Compare("NuevaClave", ErrorMessage = "Las claves no coinciden.")]
        public string ConfirmarClave { get; set; } = string.Empty;
    }
}