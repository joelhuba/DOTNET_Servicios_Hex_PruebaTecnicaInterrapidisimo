using MySqlConnector;
using PruebaTecnica.Aplicacion.Puertos;
using System.Data;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Envoltorios
{
    public sealed class UnidadDeTrabajo(MySqlConnection connection) : IUnidadDeTrabajo
    {
        public DbConnection DbConnection { get; } = connection;
        public DbTransaction? DbTransaction { get; private set; }

        public async Task AbrirAsync(CancellationToken cancellationToken)
        {
            if (DbConnection.State != ConnectionState.Open)
            {
                await DbConnection.OpenAsync(cancellationToken);
            }
        }

        public async Task BeginAsync(CancellationToken cancellationToken)
        {
            await AbrirAsync(cancellationToken);
            DbTransaction = await DbConnection.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            if (DbTransaction is not null)
            {
                await DbTransaction.CommitAsync(cancellationToken);
            }
        }

        public async Task RollbackAsync(CancellationToken cancellationToken)
        {
            if (DbTransaction is not null)
            {
                await DbTransaction.RollbackAsync(cancellationToken);
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (DbTransaction is not null)
            {
                await DbTransaction.DisposeAsync();
            }

            await DbConnection.DisposeAsync();
        }
    }
}
