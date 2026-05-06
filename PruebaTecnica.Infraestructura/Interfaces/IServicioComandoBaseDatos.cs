using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Interfaces
{
    public interface IServicioComandoBaseDatos
    {
        void AgregarParametros(DbCommand comando, object? parametros);
    }
}
