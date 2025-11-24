using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BikersFreeApp.Models;

namespace BikersFreeApp.Controllers
{
    public class MovimientoContableController : Controller
    {
        private readonly BikersFreeContext _context;

        public MovimientoContableController(BikersFreeContext context)
        {
            _context = context;
        }

        // GET: MovimientoContable
        public async Task<IActionResult> Index()
        {
            var bikersFreeContext = _context.MovimientosContables
                .Include(m => m.Miembro)
                .Include(m => m.TipoMovimiento);

            return View(await bikersFreeContext.ToListAsync());
        }

        // GET: MovimientoContable/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoContable = await _context.MovimientosContables
                .Include(m => m.Miembro)
                .Include(m => m.TipoMovimiento)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimientoContable == null)
            {
                return NotFound();
            }

            return View(movimientoContable);
        }

        // GET: MovimientoContable/Create
        public IActionResult Create()
        {
            ViewData["MiembroId"] = new SelectList(
                _context.Miembros.Select(m => new
                {
                    m.Id,
                    NombreCompleto = m.Nombre + " " + m.Apellidos +
                    (m.Alias != null ? " (" + m.Alias + ")" : "")
                }),
                "Id",
                "NombreCompleto"
            );

            ViewData["TipoMovimientoId"] = new SelectList(
                _context.TiposDeMovimiento,
                "Id",
                "Nombre"
            );

            return View();
        }

        // POST: MovimientoContable/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MiembroId,TipoMovimientoId,Monto,Fecha,Descripcion")] MovimientoContable movimientoContable)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movimientoContable);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["MiembroId"] = new SelectList(
                _context.Miembros.Select(m => new
                {
                    m.Id,
                    NombreCompleto = m.Nombre + " " + m.Apellidos +
                    (m.Alias != null ? " (" + m.Alias + ")" : "")
                }),
                "Id",
                "NombreCompleto",
                movimientoContable.MiembroId
            );

            ViewData["TipoMovimientoId"] = new SelectList(
                _context.TiposDeMovimiento,
                "Id",
                "Nombre",
                movimientoContable.TipoMovimientoId
            );

            return View(movimientoContable);
        }

        // GET: MovimientoContable/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoContable = await _context.MovimientosContables.FindAsync(id);
            if (movimientoContable == null)
            {
                return NotFound();
            }

            ViewData["MiembroId"] = new SelectList(
                _context.Miembros.Select(m => new
                {
                    m.Id,
                    NombreCompleto = m.Nombre + " " + m.Apellidos +
                    (m.Alias != null ? " (" + m.Alias + ")" : "")
                }),
                "Id",
                "NombreCompleto",
                movimientoContable.MiembroId
            );

            ViewData["TipoMovimientoId"] = new SelectList(
                _context.TiposDeMovimiento,
                "Id",
                "Nombre",
                movimientoContable.TipoMovimientoId
            );

            return View(movimientoContable);
        }

        // POST: MovimientoContable/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MiembroId,TipoMovimientoId,Monto,Fecha,Descripcion")] MovimientoContable movimientoContable)
        {
            if (id != movimientoContable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movimientoContable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoContableExists(movimientoContable.Id))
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

            ViewData["MiembroId"] = new SelectList(
                _context.Miembros.Select(m => new
                {
                    m.Id,
                    NombreCompleto = m.Nombre + " " + m.Apellidos +
                    (m.Alias != null ? " (" + m.Alias + ")" : "")
                }),
                "Id",
                "NombreCompleto",
                movimientoContable.MiembroId
            );

            ViewData["TipoMovimientoId"] = new SelectList(
                _context.TiposDeMovimiento,
                "Id",
                "Nombre",
                movimientoContable.TipoMovimientoId
            );

            return View(movimientoContable);
        }

        // GET: MovimientoContable/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoContable = await _context.MovimientosContables
                .Include(m => m.Miembro)
                .Include(m => m.TipoMovimiento)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movimientoContable == null)
            {
                return NotFound();
            }

            return View(movimientoContable);
        }

        // POST: MovimientoContable/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimientoContable = await _context.MovimientosContables.FindAsync(id);
            if (movimientoContable != null)
            {
                _context.MovimientosContables.Remove(movimientoContable);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovimientoContableExists(int id)
        {
            return _context.MovimientosContables.Any(e => e.Id == id);
        }
    }
}
