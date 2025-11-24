namespace BikersFreeApp.Models
{
    public class MovimientoContable
    {
        public int Id { get; set; }

        public int? MiembroId { get; set; }
        public Miembro? Miembro { get; set; }

        public int TipoMovimientoId { get; set; }
        public TipoDeMovimiento? TipoMovimiento { get; set; }

        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        public string? Descripcion { get; set; }
    }
}
