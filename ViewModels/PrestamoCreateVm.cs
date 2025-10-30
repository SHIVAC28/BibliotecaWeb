namespace BibliotecaWeb.ViewModels
{
    public class PrestamoCreateVm
    {
        public int UsuarioID { get; set; }
        public int EjemplarID { get; set; }
        public DateTime FechaDevolucionEstimada { get; set; }
        // Combos
        public List<BibliotecaWeb.ViewModels.SelectItemVm> Usuarios
        {
            get; set;
        } = new();
        public List<BibliotecaWeb.ViewModels.SelectItemVm> Ejemplares { get; set; } =
        new();
    }
}