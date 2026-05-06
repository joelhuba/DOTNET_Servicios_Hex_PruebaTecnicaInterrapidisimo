using PruebaTecnica.Aplicacion.DTOs.Materias;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IMateriaRepositorio
    {
        Task<IReadOnlyList<OfertaMateriaDto>> ObtenerOfertasActivasAsync(CancellationToken cancellationToken);

        Task<ResultadoOperacion<int?>> SeleccionarAsync(
            int idEstudiante,
            int idOfertaMateria,
            CancellationToken cancellationToken);

        Task<ResultadoOperacion<int?>> EliminarSeleccionAsync(
            int idEstudiante,
            int idEstudianteMateria,
            CancellationToken cancellationToken);

        Task<MateriasActualesEstudianteDto> ObtenerActualesEstudianteAsync(
            int idEstudiante,
            CancellationToken cancellationToken);

        Task<ResultadoCompanierosClaseDto> ObtenerCompanierosAsync(
            int idEstudiante,
            int idOfertaMateria,
            CancellationToken cancellationToken);
    }
}
