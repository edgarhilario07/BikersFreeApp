using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BikersFreeApp.Models
{
    public class BikersFreeContext : DbContext
    {
        public BikersFreeContext(DbContextOptions<BikersFreeContext> options)
            : base(options)
        {
        }

        public DbSet<Rango> Rangos { get; set; }
        public DbSet<Miembro> Miembros { get; set; }
        public DbSet<TipoDeMovimiento> TiposDeMovimiento { get; set; }
        public DbSet<MovimientoContable> MovimientosContables { get; set; }
        public DbSet<PagosDeCuota> PagosDeCuotas { get; set; }

    }
}
