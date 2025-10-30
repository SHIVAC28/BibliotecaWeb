using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BibliotecaWeb.Models
{
    [Table("Reservas")]
    public class Reserva
    {
        [Key]
        public int ReservaID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        [Required]
        public int EjemplarID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime FechaReserva { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? FechaLimite { get; set; }

        [ValidateNever]
        public Usuario Usuario { get; set; } = default!;

        [ValidateNever]
        public Ejemplar Ejemplar { get; set; } = default!;
    }
}