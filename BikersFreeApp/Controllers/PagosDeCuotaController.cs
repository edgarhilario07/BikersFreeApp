using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using BikersFreeApp.Models;

namespace BikersFreeApp.Controllers
{
    public class PagosDeCuotaController : Controller
    {
        private readonly BikersFreeContext _context;

        public PagosDeCuotaController(BikersFreeContext context)
        {
            _context = context;
        }

        // GET: PagosDeCuota
        public async Task<IActionResult> Index()
        {
            var pagos = _context.PagosDeCuotas
                .Include(p => p.Miembro)
                .OrderByDescending(p => p.FechaCorrespondiente);

            return View(await pagos.ToListAsync());
        }

        // GET: PagosDeCuota/Create
        public IActionResult Create()
        {
            ViewData["MiembroId"] = new SelectList(
                _context.Miembros.Select(m => new
                {
                    m.Id,
                    NombreCompleto = m.Nombre + " " + m.Apellidos +
                        (string.IsNullOrEmpty(m.Alias) ? "" : " (" + m.Alias + ")")
                }),
                "Id",
                "NombreCompleto"
            );

            return View();
        }

        // POST: PagosDeCuota/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int mesCorrespondiente,
            int anioCorrespondiente,
            PagosDeCuota pago)
        {
            // QUITAR propiedades no enviadas por el formulario
            ModelState.Remove("Miembro");
            ModelState.Remove("FechaCorrespondiente");

            // Construir la fecha del mes que se está pagando
            pago.FechaCorrespondiente = new DateTime(anioCorrespondiente, mesCorrespondiente, 1);

            // Fecha de pago por defecto: hoy
            if (pago.FechaPago == default)
                pago.FechaPago = DateTime.Now;

            // Monto por defecto: 300
            if (pago.Monto <= 0)
                pago.Monto = 300;

            // --- LÓGICA COMPLETA DE ATRASOS ---

            var hoy = DateTime.Now;

            // El mes que corresponde pagar HOY
            int mesQueDebePagar = hoy.Month - 1;
            int anioQueDebePagar = hoy.Year;

            if (mesQueDebePagar == 0)
            {
                mesQueDebePagar = 12;
                anioQueDebePagar--;
            }

            // Pago adelantado → NO atraso
            bool esPagoAdelantado =
                pago.FechaCorrespondiente.Year > anioQueDebePagar ||
                (pago.FechaCorrespondiente.Year == anioQueDebePagar &&
                 pago.FechaCorrespondiente.Month > mesQueDebePagar);

            // Pago atrasado por mes
            bool esAtrasoPorMes =
                pago.FechaCorrespondiente.Year < anioQueDebePagar ||
                (pago.FechaCorrespondiente.Year == anioQueDebePagar &&
                 pago.FechaCorrespondiente.Month < mesQueDebePagar);

            // Pago del mes correcto pero después del día 5
            bool esAtrasoPorDia =
                pago.FechaCorrespondiente.Year == anioQueDebePagar &&
                pago.FechaCorrespondiente.Month == mesQueDebePagar &&
                pago.FechaPago.Day > 5;

            // Resultado final
            pago.PagadoConAtraso = esAtrasoPorMes || esAtrasoPorDia;

            // Validación del modelo
            if (!ModelState.IsValid)
            {
                ViewData["MiembroId"] = new SelectList(
                    _context.Miembros.Select(m => new
                    {
                        m.Id,
                        NombreCompleto = m.Nombre + " " + m.Apellidos +
                            (string.IsNullOrEmpty(m.Alias) ? "" : " (" + m.Alias + ")")
                    }),
                    "Id",
                    "NombreCompleto",
                    pago.MiembroId
                );

                return View(pago);
            }

            // Guardar en BD
            _context.Add(pago);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
