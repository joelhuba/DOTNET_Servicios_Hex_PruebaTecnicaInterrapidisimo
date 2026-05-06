namespace PruebaTecnica.Aplicacion.DTOs.Estudiantes
{
    public sealed class CrearEstudianteSolicitud
    {
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string NumeroDocumento { get; init; }
        public required string Correo { get; init; }
        public required string Contrasena { get; init; }
    }

    public sealed class ActualizarEstudianteSolicitud
    {
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string NumeroDocumento { get; init; }
        public required string Correo { get; init; }
    }

    public sealed class AutenticarEstudianteSolicitud
    {
        public required string Correo { get; init; }
        public required string Contrasena { get; init; }
    }

    public sealed class EstudianteResumenDto
    {
        public int IdEstudiante { get; init; }
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string Correo { get; init; }
        public DateTime FechaRegistro { get; init; }
        public string? ProgramaCredito { get; init; }
        public int MateriasSeleccionadas { get; init; }
    }

    public sealed class EstudianteAutenticadoDto
    {
        public int IdEstudiante { get; init; }
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string Correo { get; init; }
    }

    public sealed class AutenticacionEstudianteDto
    {
        public required string Token { get; init; }
        public string TipoToken { get; init; } = "Bearer";
        public DateTime ExpiraEn { get; init; }
    }

    public sealed class TokenEstudianteGeneradoDto
    {
        public required string Token { get; init; }
        public DateTime ExpiraEn { get; init; }
    }

    public sealed class EstudianteCredencialesDto
    {
        public int IdEstudiante { get; init; }
        public required string Nombres { get; init; }
        public required string Apellidos { get; init; }
        public required string Correo { get; init; }
        public required byte[] ContrasenaHash { get; init; }
        public required byte[] ContrasenaSalt { get; init; }
        public bool Activo { get; init; }
    }
}
