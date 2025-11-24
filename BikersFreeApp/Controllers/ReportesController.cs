using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BikersFreeApp.Models;

namespace BikersFreeApp.Controllers
{
    public class ReportesController : Controller
    {
        private readonly BikersFreeContext _context;

        public ReportesController(BikersFreeContext context)
        {
            _context = context;
        }

        // GET: Reportes/BalanceMensual
        public async Task<IActionResult> BalanceMensual()
        {
            var fechaInicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var fechaFinMes = fechaInicioMes.AddMonths(1).AddDays(-1);

            var ingresos = await _context.MovimientosContables
                .Include(m => m.TipoMovimiento)
                .Where(m =>
                    m.Fecha >= fechaInicioMes &&
                    m.Fecha <= fechaFinMes &&
                    m.TipoMovimiento.EsIngreso == true)
                .SumAsync(m => (decimal?)m.Monto) ?? 0;

            var egresos = await _context.MovimientosContables
                .Include(m => m.TipoMovimiento)
                .Where(m =>
                    m.Fecha >= fechaInicioMes &&
                    m.Fecha <= fechaFinMes &&
                    m.TipoMovimiento.EsIngreso == false)
                .SumAsync(m => (decimal?)m.Monto) ?? 0;

            ViewBag.Ingresos = ingresos;
            ViewBag.Egresos = egresos;
            ViewBag.Balance = ingresos - egresos;

            return View();
        }
    }
}
