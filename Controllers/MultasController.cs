using BibliotecaWeb.Data;
using BibliotecaWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BibliotecaWeb.Controllers
{
    [Authorize(Roles = "Administrador,Bibliotecario")]
    public class MultasController : Controller
    {
        private readonly BibliotecaWebContext _context;

        public MultasController(BibliotecaWebContext context)
        {
            _context = context;
        }

        // GET: Multas
        public async Task<IActionResult> Index()
        {
            var bibliotecaWebContext = _context.Multas.Include(m => m.Prestamo).Include(m => m.Usuario);
            return View(await bibliotecaWebContext.ToListAsync());
        }

        // GET: Multas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var multa = await _context.Multas
                .Include(m => m.Prestamo)
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.MultaID == id);
            if (multa == null)
            {
                return NotFound();
            }

            return View(multa);
        }

        // GET: Multas/Create
        public IActionResult Create()
        {
            ViewData["PrestamoID"] = new SelectList(_context.Prestamos, "PrestamoID", "PrestamoID");
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido");
            return View();
        }

        // POST: Multas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MultaID,UsuarioID,PrestamoID,Monto,Motivo,FechaRegistro")] Multa multa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(multa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PrestamoID"] = new SelectList(_context.Prestamos, "PrestamoID", "PrestamoID", multa.PrestamoID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", multa.UsuarioID);
            return View(multa);
        }

        // GET: Multas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var multa = await _context.Multas.FindAsync(id);
            if (multa == null)
            {
                return NotFound();
            }
            ViewData["PrestamoID"] = new SelectList(_context.Prestamos, "PrestamoID", "PrestamoID", multa.PrestamoID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", multa.UsuarioID);
            return View(multa);
        }

        // POST: Multas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MultaID,UsuarioID,PrestamoID,Monto,Motivo,FechaRegistro")] Multa multa)
        {
            if (id != multa.MultaID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(multa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MultaExists(multa.MultaID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PrestamoID"] = new SelectList(_context.Prestamos, "PrestamoID", "PrestamoID", multa.PrestamoID);
            ViewData["UsuarioID"] = new SelectList(_context.Usuarios, "UsuarioID", "Apellido", multa.UsuarioID);
            return View(multa);
        }

        // GET: Multas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var multa = await _context.Multas
                .Include(m => m.Prestamo)
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.MultaID == id);
            if (multa == null)
            {
                return NotFound();
            }

            return View(multa);
        }

        // POST: Multas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var multa = await _context.Multas.FindAsync(id);
            if (multa != null)
            {
                _context.Multas.Remove(multa);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MultaExists(int id)
        {
            return _context.Multas.Any(e => e.MultaID == id);
        }
    }
}
