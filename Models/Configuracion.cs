using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.Models
{
    public class Configuracion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
        [StringLength(200)]
        [Display(Name = "Nombre de la empresa")]
        public string NombreEmpresa { get; set; } = "Grafitext";

        [StringLength(300)]
        [Display(Name = "Ruta del logo")]
        public string? LogoRuta { get; set; }

        [StringLength(200)]
        [Display(Name = "Nombre de impresora")]
        public string? NombreImpresora { get; set; }

        [Display(Name = "Permitir doble registro diario")]
        public bool PermitirDuplicadoDiario { get; set; } = false;

        [StringLength(300)]
        [Display(Name = "Texto encabezado ticket")]
        public string? TextoEncabezadoTicket { get; set; }

        [StringLength(300)]
        [Display(Name = "Texto pie ticket")]
        public string? TextoPieTicket { get; set; }

        [Display(Name = "Impresión automática")]
        public bool ImpresionAutomatica { get; set; } = true;

        [Display(Name = "Copias ticket")]
        [Range(1, 10, ErrorMessage = "La cantidad de copias debe estar entre 1 y 10.")]
        public int CopiasTicket { get; set; } = 1;

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Display(Name = "Fecha de actualización")]
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;
    }
}