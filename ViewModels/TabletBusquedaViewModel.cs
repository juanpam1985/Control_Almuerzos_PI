using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.ViewModels
{
    public class TabletBusquedaViewModel
    {
        [Required(ErrorMessage = "Debe ingresar el código.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        public string? Mensaje { get; set; }
    }
}