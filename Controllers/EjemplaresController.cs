using BibliotecaWeb.Data;
using BibliotecaWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class EjemplaresController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public EjemplaresController(BibliotecaWebContext context)
        {
            _context = context;
        }

        // GET: Ejemplares
        public async Task<IActionResult> Index()
        {
            var ejemplares = _context.Ejemplares.Include(e => e.Libro);
            return View(await ejemplares.ToListAsync());
        }

        // GET: Ejemplares/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var ejemplar = await _context.Ejemplares
                .Include(e => e.Libro)
                .FirstOrDefaultAsync(m => m.EjemplarID == id);

            if (ejemplar == null)
                return NotFound();

            return View(ejemplar);
        }

        // GET: Ejemplares/Create
        public IActionResult Create()
        {
            ViewData["LibroID"] = new SelectList(_context.Libros, "LibroID", "Titulo");
            return View();
        }

        // POST: Ejemplares/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EjemplarID,LibroID,CodigoEjemplar,Estado,FechaAdquisicion")] Ejemplar ejemplar)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ejemplar);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = $"Ejemplar \"{ejemplar.CodigoEjemplar}\" registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["LibroID"] = new SelectList(_context.Libros, "LibroID", "Titulo", ejemplar.LibroID);
            return View(ejemplar);
        }

        // GET: Ejemplares/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ejemplar = await _context.Ejemplares.FindAsync(id);
            if (ejemplar == null)
                return NotFound();

            ViewData["LibroID"] = new SelectList(_context.Libros, "LibroID", "Titulo", ejemplar.LibroID);
            return View(ejemplar);
        }

        // POST: Ejemplares/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EjemplarID,LibroID,CodigoEjemplar,Estado,FechaAdquisicion")] Ejemplar ejemplar)
        {
            if (id != ejemplar.EjemplarID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ejemplar);
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] = $"Ejemplar \"{ejemplar.CodigoEjemplar}\" actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EjemplarExists(ejemplar.EjemplarID))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["LibroID"] = new SelectList(_context.Libros, "LibroID", "Titulo", ejemplar.LibroID);
            return View(ejemplar);
        }

        // GET: Ejemplares/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var ejemplar = await _context.Ejemplares
                .Include(e => e.Libro)
                .FirstOrDefaultAsync(m => m.EjemplarID == id);

            if (ejemplar == null)
                return NotFound();

            return View(ejemplar);
        }

        // POST: Ejemplares/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ejemplar = await _context.Ejemplares.FindAsync(id);
            if (ejemplar != null)
            {
                _context.Ejemplares.Remove(ejemplar);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = $"Ejemplar \"{ejemplar.CodigoEjemplar}\" eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EjemplarExists(int id)
        {
            return _context.Ejemplares.Any(e => e.EjemplarID == id);
        }
    }
}