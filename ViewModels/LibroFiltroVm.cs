namespace BibliotecaWeb.ViewModels
{
    public class LibroFiltroVm
    {
        public string? Titulo { get; set; }
        public string? Autor { get; set; }
        public string? ISBN { get; set; }
        public int? CategoriaID { get; set; }

        // Para paginación
        public int PaginaActual { get; set; } = 1;
        public int RegistrosPorPagina { get; set; } = 10;
    }
}