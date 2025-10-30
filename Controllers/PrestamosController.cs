using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Data;
using BibliotecaWeb.Models;
using BibliotecaWeb.ViewModels;


namespace BibliotecaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class PrestamosController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public PrestamosController(BibliotecaWebContext context)
        {
            _context = context;
        }

        // GET: Prestamos
        public async Task<IActionResult> Index()
        {
            var prestamos = await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                    .ThenInclude(e => e.Libro)
                .OrderByDescending(p => p.FechaPrestamo)
                .ToListAsync();

            return View(prestamos);
        }

        // GET: Prestamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                    .ThenInclude(e => e.Libro)
                .FirstOrDefaultAsync(m => m.PrestamoID == id);

            if (prestamo == null) return NotFound();

            return View(prestamo);
        }

        // GET: Prestamos/Create
        public async Task<IActionResult> Create()
        {
            var vm = new PrestamoCreateVm
            {
                FechaDevolucionEstimada = DateTime.Today.AddDays(7)
            };
            await CargarCombos(vm);
            return View(vm);
        }

        // POST: Prestamos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrestamoCreateVm vm)
        {
            if (vm.FechaDevolucionEstimada.Date < DateTime.Today)
                ModelState.AddModelError(nameof(vm.FechaDevolucionEstimada), "La fecha estimada no puede ser menor a hoy.");

            var ejemplar = await _context.Ejemplares
                .Include(e => e.Libro)
                .FirstOrDefaultAsync(e => e.EjemplarID == vm.EjemplarID);

            if (ejemplar == null)
                ModelState.AddModelError(nameof(vm.EjemplarID), "El ejemplar seleccionado no existe.");

            if (ejemplar != null && !string.Equals(ejemplar.Estado, "Disponible", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(vm.EjemplarID), $"El ejemplar no está disponible (estado actual: {ejemplar.Estado}).");

            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.UsuarioID == vm.UsuarioID);
            if (!usuarioExiste)
                ModelState.AddModelError(nameof(vm.UsuarioID), "El usuario seleccionado no existe.");

            if (!ModelState.IsValid)
            {
                await CargarCombos(vm);
                return View(vm);
            }

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var prestamo = new Prestamo
                {
                    UsuarioID = vm.UsuarioID,
                    EjemplarID = vm.EjemplarID,
                    FechaPrestamo = DateTime.Now,
                    FechaDevolucionEstimada = vm.FechaDevolucionEstimada.Date,
                    FechaDevolucionReal = null
                };

                _context.Prestamos.Add(prestamo);
                ejemplar!.Estado = "Prestado";
                _context.Ejemplares.Update(ejemplar);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["Success"] = $"Préstamo creado. Ejemplar '{ejemplar.CodigoEjemplar}' de '{ejemplar.Libro.Titulo}' prestado al usuario #{vm.UsuarioID}.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Ocurrió un error al crear el préstamo: " + ex.Message;
                await CargarCombos(vm);
                return View(vm);
            }
        }

        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            var vm = new PrestamoEditVm
            {
                PrestamoID = prestamo.PrestamoID,
                FechaDevolucionEstimada = prestamo.FechaDevolucionEstimada
            };

            return View(vm);
        }

        // POST: Prestamos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PrestamoEditVm vm)
        {
            if (!await _context.Prestamos.AnyAsync(p => p.PrestamoID == vm.PrestamoID))
                return NotFound();

            if (vm.FechaDevolucionEstimada.Date < DateTime.Today)
                ModelState.AddModelError(nameof(vm.FechaDevolucionEstimada), "La fecha estimada no puede ser menor a hoy.");

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var prestamo = await _context.Prestamos.FindAsync(vm.PrestamoID);
                prestamo!.FechaDevolucionEstimada = vm.FechaDevolucionEstimada.Date;
                _context.Update(prestamo);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Fecha de devolución estimada actualizada.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Prestamos.AnyAsync(p => p.PrestamoID == vm.PrestamoID))
                    return NotFound();
                throw;
            }
        }

        // GET: Prestamos/Devolver/5
        public async Task<IActionResult> Devolver(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                    .ThenInclude(e => e.Libro)
                .FirstOrDefaultAsync(p => p.PrestamoID == id);

            if (prestamo == null) return NotFound();

            if (prestamo.FechaDevolucionReal != null)
            {
                TempData["Info"] = "Este préstamo ya fue devuelto.";
                return RedirectToAction(nameof(Index));
            }

            return View(prestamo);
        }

        // POST: Prestamos/Devolver/5
        [HttpPost, ActionName("Devolver")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DevolverConfirmed(int id)
        {
            var prestamo = await _context.Prestamos
                .Include(p => p.Ejemplar)
                .FirstOrDefaultAsync(p => p.PrestamoID == id);

            if (prestamo == null) return NotFound();

            if (prestamo.FechaDevolucionReal != null)
            {
                TempData["Info"] = "Este préstamo ya fue devuelto.";
                return RedirectToAction(nameof(Index));
            }

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                prestamo.FechaDevolucionReal = DateTime.Today;
                _context.Prestamos.Update(prestamo);

                var ejemplar = prestamo.Ejemplar!;
                ejemplar.Estado = "Disponible";
                _context.Ejemplares.Update(ejemplar);

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["Success"] = "Devolución registrada y ejemplar marcado como Disponible.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                TempData["Error"] = "Ocurrió un error al devolver el ejemplar: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar)
                    .ThenInclude(e => e.Libro)
                .FirstOrDefaultAsync(m => m.PrestamoID == id);

            if (prestamo == null) return NotFound();

            if (prestamo.FechaDevolucionReal == null)
                TempData["Info"] = "No puedes eliminar un préstamo activo. Devuélvelo primero.";

            return View(prestamo);
        }

        // POST: Prestamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            if (prestamo.FechaDevolucionReal == null)
            {
                TempData["Info"] = "No puedes eliminar un préstamo activo. Devuélvelo primero.";
                return RedirectToAction(nameof(Index));
            }

            _context.Prestamos.Remove(prestamo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Préstamo eliminado.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCombos(PrestamoCreateVm vm)
        {
            // Usuarios
            vm.Usuarios = await _context.Usuarios
                .OrderBy(u => u.Nombre).ThenBy(u => u.Apellido)
                .Select(u => new SelectItemVm
                {
                    Value = u.UsuarioID.ToString(),
                    Text = $"{u.Nombre} {u.Apellido} (ID {u.UsuarioID})"
                })
                .ToListAsync();

            // Ejemplares disponibles con título
            vm.Ejemplares = await _context.Ejemplares
                .Include(e => e.Libro)
                .Where(e => e.Estado == "Disponible")
                .OrderBy(e => e.Libro.Titulo).ThenBy(e => e.CodigoEjemplar)
                .Select(e => new SelectItemVm
                {
                    Value = e.EjemplarID.ToString(),
                    Text = $"{e.Libro.Titulo} - [{e.CodigoEjemplar}]"
                })
                .ToListAsync();
        }
    }
}