using PruebaTecnica.Aplicacion.DTOs.ProgramasCredito;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IProgramaCreditoRepositorio
    {
        Task<IReadOnlyList<ProgramaCreditoDto>> ObtenerActivosAsync(CancellationToken cancellationToken);

        Task<IReadOnlyList<ProgramaCreditoEstudianteDto>> ObtenerPorEstudianteAsync(
            int idEstudiante,
            CancellationToken cancellationToken);

        Task<ResultadoOperacion<int?>> AdherirAsync(
            int idEstudiante,
            int idProgramaCredito,
            CancellationToken cancellationToken);
    }
}
