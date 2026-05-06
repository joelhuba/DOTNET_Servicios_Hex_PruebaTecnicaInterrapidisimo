using PruebaTecnica.Infraestructura.Interfaces;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Services
{
    public sealed class ServicioComandoBaseDatos : IServicioComandoBaseDatos
    {
        public void AgregarParametros(DbCommand comando, object? parametros)
        {
            if (parametros is null)
            {
                return;
            }

            foreach (var propiedad in parametros.GetType().GetProperties())
            {
                DbParameter parametro = comando.CreateParameter();
                parametro.ParameterName = propiedad.Name;
                parametro.Value = propiedad.GetValue(parametros) ?? DBNull.Value;
                comando.Parameters.Add(parametro);
            }
        }
    }
}
