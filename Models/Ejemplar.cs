using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BibliotecaWeb.Models
{
    [Table("Ejemplares")]
    public class Ejemplar
    {
        [Key]
        public int EjemplarID { get; set; }

        [Required]
        public int LibroID { get; set; }

        [Required, StringLength(50)]
        public string CodigoEjemplar { get; set; } = default!; // único por libro o global

        [StringLength(50)]
        public string? Estado { get; set; } = "Disponible"; // Disponible, Prestado, Dañado, Perdido

        [DataType(DataType.Date)]
        public DateTime? FechaAdquisicion { get; set; }

        //  Propiedad de navegación ignorada en validación
        [ValidateNever]
        public Libro Libro { get; set; } = default!;
    }
}