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
    public class TipoDeMovimientosController : Controller
    {
        private readonly BikersFreeContext _context;

        public TipoDeMovimientosController(BikersFreeContext context)
        {
            _context = context;
        }

        // GET: TipoDeMovimientos
        public async Task<IActionResult> Index()
        {
            return View(await _context.TiposDeMovimiento.ToListAsync());
        }

        // GET: TipoDeMovimientos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDeMovimiento = await _context.TiposDeMovimiento
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipoDeMovimiento == null)
            {
                return NotFound();
            }

            return View(tipoDeMovimiento);
        }

        // GET: TipoDeMovimientos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoDeMovimientos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,EsIngreso")] TipoDeMovimiento tipoDeMovimiento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoDeMovimiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoDeMovimiento);
        }

        // GET: TipoDeMovimientos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDeMovimiento = await _context.TiposDeMovimiento.FindAsync(id);
            if (tipoDeMovimiento == null)
            {
                return NotFound();
            }
            return View(tipoDeMovimiento);
        }

        // POST: TipoDeMovimientos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,EsIngreso")] TipoDeMovimiento tipoDeMovimiento)
        {
            if (id != tipoDeMovimiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoDeMovimiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoDeMovimientoExists(tipoDeMovimiento.Id))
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
            return View(tipoDeMovimiento);
        }

        // GET: TipoDeMovimientos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDeMovimiento = await _context.TiposDeMovimiento
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipoDeMovimiento == null)
            {
                return NotFound();
            }

            return View(tipoDeMovimiento);
        }

        // POST: TipoDeMovimientos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoDeMovimiento = await _context.TiposDeMovimiento.FindAsync(id);
            if (tipoDeMovimiento != null)
            {
                _context.TiposDeMovimiento.Remove(tipoDeMovimiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoDeMovimientoExists(int id)
        {
            return _context.TiposDeMovimiento.Any(e => e.Id == id);
        }
    }
}
