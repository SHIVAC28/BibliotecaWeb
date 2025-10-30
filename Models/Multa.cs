using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaWeb.Models
{
    [Table("Multas")]
    public class Multa
    {
        [Key]
        public int MultaID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [Required]
        public int PrestamoID { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Monto { get; set; }

        [StringLength(200)]
        public string? Motivo { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Navegación
        public Usuario Usuario { get; set; } = default!;
        public Prestamo Prestamo { get; set; } = default!;
    }
}