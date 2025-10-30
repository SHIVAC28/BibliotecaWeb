using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BibliotecaWeb.Models
{
    [Table("Autores")]
    public class Autor
    {
        [Key]
        public int AutorID { get; set; }
        [Required, StringLength(100)]
        public string Nombre { get; set; } = default!;
        [Required, StringLength(100)]
        public string Apellido { get; set; } = default!;
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}