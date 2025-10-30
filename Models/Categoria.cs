using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaWeb.Models
{
    [Table("Categorias")]
    public class Categoria
    {
        [Key]
        public int CategoriaID { get; set; }
        [Required, StringLength(50)]
        public string Nombre { get; set; } = default!;
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}