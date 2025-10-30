using BibliotecaWeb.Data;
using BibliotecaWeb.Models;
using BibliotecaWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class LibrosController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public LibrosController(BibliotecaWebContext context)
        {
            _context = context;
        }

        // ? Método para registrar en la bitácora
        private async Task RegistrarBitacora(string accion, string entidad)
        {
            var usuario = User.Identity?.Name ?? "Sistema";
            var log = new Bitacora
            {
                Usuario = usuario,
                Accion = accion,
                Entidad = entidad,
                Fecha = DateTime.Now
            };
            _context.Bitacoras.Add(log);
            await _context.SaveChangesAsync();
        }

        // GET: Libros
        public async Task<IActionResult> Index(LibroFiltroVm filtro)
        {
            var query = _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filtro.Titulo))
                query = query.Where(l => l.Titulo.Contains(filtro.Titulo));

            if (!string.IsNullOrEmpty(filtro.Autor))
                query = query.Where(l => l.Autor.Nombre.Contains(filtro.Autor) || l.Autor.Apellido.Contains(filtro.Autor));

            if (!string.IsNullOrEmpty(filtro.ISBN))
                query = query.Where(l => l.ISBN.Contains(filtro.ISBN));

            if (filtro.CategoriaID.HasValue)
                query = query.Where(l => l.CategoriaID == filtro.CategoriaID);

            int total = await query.CountAsync();
            var libros = await query
                .Skip((filtro.PaginaActual - 1) * filtro.RegistrosPorPagina)
                .Take(filtro.RegistrosPorPagina)
                .ToListAsync();

            ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / filtro.RegistrosPorPagina);
            ViewBag.Filtro = filtro;
            ViewBag.Categorias = await _context.Categorias.ToListAsync();

            return View(libros);
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(m => m.LibroID == id);

            if (libro == null)
                return NotFound();

            return View(libro);
        }

        // GET: Libros/Create
        public IActionResult Create()
        {
            ViewData["AutorID"] = new SelectList(_context.Autores, "AutorID", "Apellido");
            ViewData["CategoriaID"] = new SelectList(_context.Categorias, "CategoriaID", "Nombre");
            return View();
        }

        // POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _context.Libros.Add(libro);
                await _context.SaveChangesAsync();

                var ejemplar = new Ejemplar
                {
                    CodigoEjemplar = $"EJ-{libro.LibroID}-{DateTime.Now:yyyyMMddHHmmss}",
                    Estado = "Disponible",
                    FechaAdquisicion = DateTime.Now,
                    LibroID = libro.LibroID
                };

                _context.Ejemplares.Add(ejemplar);
                await _context.SaveChangesAsync();

                await RegistrarBitacora("Crear", $"Libro: {libro.Titulo}");
                await RegistrarBitacora("Crear", $"Ejemplar: {ejemplar.CodigoEjemplar}");

                TempData["Mensaje"] = $"Libro registrado. Ejemplar {ejemplar.CodigoEjemplar} de \"{libro.Titulo}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["AutorID"] = new SelectList(_context.Autores, "AutorID", "Nombre", libro.AutorID);
            ViewData["CategoriaID"] = new SelectList(_context.Categorias, "CategoriaID", "Nombre", libro.CategoriaID);
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var libro = await _context.Libros.FindAsync(id);
            if (libro == null)
                return NotFound();

            ViewData["AutorID"] = new SelectList(_context.Autores, "AutorID", "Apellido", libro.AutorID);
            ViewData["CategoriaID"] = new SelectList(_context.Categorias, "CategoriaID", "Nombre", libro.CategoriaID);
            return View(libro);
        }

        // POST: Libros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LibroID,Titulo,AutorID,CategoriaID,ISBN,FechaPublicacion")] Libro libro)
        {
            if (id != libro.LibroID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libro);
                    await _context.SaveChangesAsync();

                    await RegistrarBitacora("Editar", $"Libro: {libro.Titulo}");
                    TempData["Mensaje"] = $"Libro \"{libro.Titulo}\" actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibroExists(libro.LibroID))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["AutorID"] = new SelectList(_context.Autores, "AutorID", "Apellido", libro.AutorID);
            ViewData["CategoriaID"] = new SelectList(_context.Categorias, "CategoriaID", "Nombre", libro.CategoriaID);
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var libro = await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(m => m.LibroID == id);

            if (libro == null)
                return NotFound();

            return View(libro);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();

                await RegistrarBitacora("Eliminar", $"Libro: {libro.Titulo}");
                TempData["Mensaje"] = $"Libro \"{libro.Titulo}\" eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool LibroExists(int id)
        {
            return _context.Libros.Any(e => e.LibroID == id);
        }
    }
}