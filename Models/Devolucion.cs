using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BibliotecaWeb.Models
{
    [Table("Devoluciones")]
    public class Devolucion
    {
        [Key]
        public int DevolucionID { get; set; }

        [Required]
        public int PrestamoID { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaDevolucion { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string? Observaciones { get; set; }

        
        public Prestamo Prestamo { get; set; } = default!;
    }
}