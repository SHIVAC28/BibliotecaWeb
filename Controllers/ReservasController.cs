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
    public class ReservasController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public ReservasController(BibliotecaWebContext context)
        {
            _context = context;
        }

        // GET: Reservas
        public async Task<IActionResult> Index()
        {
            var reservas = _context.Reservas.Include(r => r.Ejemplar).Include(r => r.Usuario);
            return View(await reservas.ToListAsync());
        }

        // GET: Reservas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var reserva = await _context.Reservas
                .Include(r => r.Ejemplar)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(m => m.ReservaID == id);

            if (reserva == null)
                return NotFound();

            return View(reserva);
        }

        // GET: Reservas/Create
        public IActionResult Create()
        {
            ViewData["EjemplarID"] = new SelectList(_context.Ejemplares, "EjemplarID", "CodigoEjemplar");
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido");
            return View();
        }

        // POST: Reservas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReservaID,UsuarioID,EjemplarID,FechaReserva,FechaLimite")] Reserva reserva)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reserva);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = $"Reserva registrada correctamente para el ejemplar \"{reserva.EjemplarID}\".";
                return RedirectToAction(nameof(Index));
            }

            ViewData["EjemplarID"] = new SelectList(_context.Ejemplares, "EjemplarID", "CodigoEjemplar", reserva.EjemplarID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", reserva.UsuarioID);
            return View(reserva);
        }

        // GET: Reservas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return NotFound();

            ViewData["EjemplarID"] = new SelectList(_context.Ejemplares, "EjemplarID", "CodigoEjemplar", reserva.EjemplarID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", reserva.UsuarioID);
            return View(reserva);
        }

        // POST: Reservas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReservaID,UsuarioID,EjemplarID,FechaReserva,FechaLimite")] Reserva reserva)
        {
            if (id != reserva.ReservaID)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reserva);
                    await _context.SaveChangesAsync();

                    TempData["Mensaje"] = $"Reserva actualizada correctamente para el ejemplar \"{reserva.EjemplarID}\".";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservaExists(reserva.ReservaID))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewData["EjemplarID"] = new SelectList(_context.Ejemplares, "EjemplarID", "CodigoEjemplar", reserva.EjemplarID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", reserva.UsuarioID);
            return View(reserva);
        }

        // GET: Reservas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var reserva = await _context.Reservas
                .Include(r => r.Ejemplar)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(m => m.ReservaID == id);

            if (reserva == null)
                return NotFound();

            return View(reserva);
        }

        // POST: Reservas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = $"Reserva eliminada correctamente para el ejemplar \"{reserva.EjemplarID}\".";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ReservaExists(int id)
        {
            return _context.Reservas.Any(e => e.ReservaID == id);
        }
    }
}