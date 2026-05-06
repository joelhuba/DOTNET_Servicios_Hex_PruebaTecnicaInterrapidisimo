using System.Data.Common;

namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IUnidadDeTrabajo : IAsyncDisposable
    {
        DbConnection DbConnection { get; }
        DbTransaction? DbTransaction { get; }

        Task AbrirAsync(CancellationToken cancellationToken);
        Task BeginAsync(CancellationToken cancellationToken);
        Task CommitAsync(CancellationToken cancellationToken);
        Task RollbackAsync(CancellationToken cancellationToken);
    }
}
