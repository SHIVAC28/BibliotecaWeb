using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BibliotecaWeb.Models
{
    [Table("Prestamos")]
    public class Prestamo
    {
        [Key]
        public int PrestamoID { get; set; }
        [Required]
        public int UsuarioID { get; set; }
        [Required]
        public int EjemplarID { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime FechaPrestamo { get; set; } = DateTime.Now; // mapea a GETDATE() por default en SQL
         [DataType(DataType.Date)]
    [Required]
        public DateTime FechaDevolucionEstimada { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaDevolucionReal { get; set; }
        // Nav
        public Usuario Usuario { get; set; } = default!;
        public Ejemplar Ejemplar { get; set; } = default!;
    }
}