using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.ViewModels
{
    public class EmpleadoCargaMasivaViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un archivo Excel.")]
        [Display(Name = "Archivo Excel")]
        public IFormFile? ArchivoExcel { get; set; }

        public int TotalFilas { get; set; }
        public int Insertados { get; set; }
        public int Actualizados { get; set; }
        public int Omitidos { get; set; }

        public List<string> Errores { get; set; } = new();
    }
}