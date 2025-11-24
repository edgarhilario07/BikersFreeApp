using System;

namespace BikersFreeApp.Models
{
    public class PagosDeCuota
    {
        public int Id { get; set; }

        public int MiembroId { get; set; }
        public Miembro Miembro { get; set; }

        // Nuevo: Mes y Año seleccionados
        public int MesCorrespondiente { get; set; }
        public int AnioCorrespondiente { get; set; }

        public DateTime FechaCorrespondiente { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Now;

        public decimal Monto { get; set; } = 300;

        public bool PagadoConAtraso { get; set; }
    }
}
