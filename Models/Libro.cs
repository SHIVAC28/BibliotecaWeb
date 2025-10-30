using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BibliotecaWeb.Models
{
    public class Libro
    {
        public int LibroID { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un autor.")]
        public int AutorID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar una categoría válida.")]
        public int CategoriaID { get; set; }

        [Required(ErrorMessage = "El ISBN es obligatorio.")]
        [StringLength(20)]
        public string ISBN { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaPublicacion { get; set; }

        [ValidateNever]
        public Autor Autor { get; set; }

        [ValidateNever]
        public Categoria Categoria { get; set; }

        
        public ICollection<Ejemplar> Ejemplares { get; set; } = new List<Ejemplar>();
    }
}