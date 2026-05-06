namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class Profesor
    {
        public int IdProfesor { get; init; }
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public string? Correo { get; init; }
        public bool Activo { get; init; }
    }
}
