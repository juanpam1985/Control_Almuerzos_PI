using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Control_Almuerzos.Models
{
    public class Area
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del área es obligatorio.")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}