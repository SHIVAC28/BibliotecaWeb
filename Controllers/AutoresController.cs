using BibliotecaWeb.Data;
using BibliotecaWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace BibliotecaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class AutoresController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public AutoresController(BibliotecaWebContext context)
        {
            _context = context;
        }

        //  Método para registrar en la bitácora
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

        // GET: Autores
        public async Task<IActionResult> Index()
        {
            return View(await _context.Autores.ToListAsync());
        }

        // GET: Autores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Autores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Autor autor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(autor);
                await _context.SaveChangesAsync();

                await RegistrarBitacora("Crear", $"Autor: {autor.Nombre} {autor.Apellido}");
                TempData["Mensaje"] = $"Autor \"{autor.Nombre} {autor.Apellido}\" registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(autor);
        }

        // GET: Autores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var autor = await _context.Autores.FindAsync(id);
            if (autor == null)
                return NotFound();

            return View(autor);
        }

        // POST: Autores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Autor autor)
        {
            if (id != autor.AutorID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(autor);
                    await _context.SaveChangesAsync();

                    await RegistrarBitacora("Editar", $"Autor: {autor.Nombre} {autor.Apellido}");
                    TempData["Mensaje"] = $"Autor \"{autor.Nombre} {autor.Apellido}\" actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AutorExists(autor.AutorID))
                        return NotFound();
                    else
                        throw;
                }
            }
            return View(autor);
        }

        // GET: Autores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var autor = await _context.Autores
                .FirstOrDefaultAsync(m => m.AutorID == id);
            if (autor == null)
                return NotFound();

            return View(autor);
        }

        // POST: Autores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();

                await RegistrarBitacora("Eliminar", $"Autor: {autor.Nombre} {autor.Apellido}");
                TempData["Mensaje"] = $"Autor \"{autor.Nombre} {autor.Apellido}\" eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AutorExists(int id)
        {
            return _context.Autores.Any(e => e.AutorID == id);
        }
    }
}
