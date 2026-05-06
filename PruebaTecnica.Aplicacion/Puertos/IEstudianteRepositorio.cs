using PruebaTecnica.Aplicacion.DTOs.Estudiantes;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IEstudianteRepositorio
    {
        Task<ResultadoOperacion<int?>> CrearAsync(
            CrearEstudianteSolicitud solicitud,
            byte[] contrasenaHash,
            byte[] contrasenaSalt,
            CancellationToken cancellationToken);

        Task<ResultadoOperacion<int?>> ActualizarAsync(
            int idEstudiante,
            ActualizarEstudianteSolicitud solicitud,
            CancellationToken cancellationToken);

        Task<ResultadoOperacion<int?>> DesactivarAsync(
            int idEstudiante,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<EstudianteResumenDto>> ObtenerTodosAsync(
            int idEstudianteActual,
            CancellationToken cancellationToken);

        Task<EstudianteCredencialesDto?> ObtenerCredencialesAsync(
            string correo,
            CancellationToken cancellationToken);
    }
}
