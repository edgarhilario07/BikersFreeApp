namespace BikersFreeApp.Models
{
    public class Miembro
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }
        public string? Apellidos { get; set; }
        public string? Alias { get; set; }
        public string? Telefono { get; set; }

        public DateTime? FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }

        public int RangoId { get; set; }
        public Rango? Rango { get; set; }

        public bool Activo { get; set; } = true;
    }
}
