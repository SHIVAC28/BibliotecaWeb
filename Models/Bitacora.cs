using System;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaWeb.Models
{
    public class Bitacora
    {
        public int BitacoraID { get; set; }

        [Required]
        public string Usuario { get; set; } = default!;

        [Required]
        public string Accion { get; set; } = default!;

        [Required]
        public string Entidad { get; set; } = default!;

        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}