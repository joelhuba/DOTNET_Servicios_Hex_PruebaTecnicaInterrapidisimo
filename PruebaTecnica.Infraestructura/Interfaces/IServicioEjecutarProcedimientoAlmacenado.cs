using PruebaTecnica.Infraestructura.Envoltorios;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Interfaces
{
    public interface IServicioEjecutarProcedimientoAlmacenado
    {
        Task<RespuestaProcedimientoAlmacenado> EjecutarAsync(
            string nombreProcedimiento,
            object? parametros,
            CancellationToken cancellationToken);

        Task<RespuestaProcedimientoAlmacenado> EjecutarListadoAsync<TResultado>(
            string nombreProcedimiento,
            object? parametros,
            Func<DbDataReader, CancellationToken, Task<List<TResultado>>> mapear,
            CancellationToken cancellationToken);

        Task<RespuestaProcedimientoAlmacenado> EjecutarObjetoAsync<TResultado>(
            string nombreProcedimiento,
            object? parametros,
            Func<DbDataReader, CancellationToken, Task<TResultado?>> mapear,
            CancellationToken cancellationToken);
    }
}
