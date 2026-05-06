namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class Estudiante
    {
        public int IdEstudiante { get; init; }
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string NumeroDocumento { get; init; }
        public required string Correo { get; init; }
        public DateTime FechaRegistro { get; init; }
        public bool Activo { get; init; }
    }
}
