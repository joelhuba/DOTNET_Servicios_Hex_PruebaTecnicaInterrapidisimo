using Microsoft.Extensions.Logging;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Interfaces;
using System.Data;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Services
{
    public sealed class ServicioEjecutarProcedimientoAlmacenado(
        IUnidadDeTrabajo unidadDeTrabajo,
        IServicioComandoBaseDatos servicioComandoBaseDatos,
        ILogger<ServicioEjecutarProcedimientoAlmacenado> logService)
        : IServicioEjecutarProcedimientoAlmacenado
    {
        private readonly IUnidadDeTrabajo _unidadDeTrabajo = unidadDeTrabajo;
        private readonly IServicioComandoBaseDatos _servicioComandoBaseDatos = servicioComandoBaseDatos;
        private readonly ILogger<ServicioEjecutarProcedimientoAlmacenado> _logService = logService;

        public async Task<RespuestaProcedimientoAlmacenado> EjecutarAsync(
            string nombreProcedimiento,
            object? parametros,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = new() { EsExitoso = false };

            try
            {
                await using DbCommand comando = await CrearComandoAsync(
                    nombreProcedimiento,
                    parametros,
                    cancellationToken);

                await using DbDataReader lector = await comando.ExecuteReaderAsync(cancellationToken);

                if (await lector.ReadAsync(cancellationToken))
                {
                    respuesta.EsExitoso = LeerBooleano(lector, "EsExitoso", "IsSuccess");
                    respuesta.Mensaje = LeerTexto(lector, "Mensaje", "Message");
                    respuesta.Datos = LeerDatosAdicionales(lector);
                }
            }
            catch (Exception ex)
            {
                ManejarExcepcion(ex, nombreProcedimiento, respuesta);
            }

            return respuesta;
        }

        public async Task<RespuestaProcedimientoAlmacenado> EjecutarListadoAsync<TResultado>(
            string nombreProcedimiento,
            object? parametros,
            Func<DbDataReader, CancellationToken, Task<List<TResultado>>> mapear,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = new() { EsExitoso = false };

            try
            {
                await using DbCommand comando = await CrearComandoAsync(
                    nombreProcedimiento,
                    parametros,
                    cancellationToken);

                await using DbDataReader lector = await comando.ExecuteReaderAsync(cancellationToken);
                List<TResultado> resultados = await mapear(lector, cancellationToken);

                respuesta.Datos = resultados;
                respuesta.Mensaje = "Operación exitosa.";
                respuesta.EsExitoso = true;
            }
            catch (Exception ex)
            {
                ManejarExcepcion(ex, nombreProcedimiento, respuesta);
            }

            return respuesta;
        }

        public async Task<RespuestaProcedimientoAlmacenado> EjecutarObjetoAsync<TResultado>(
            string nombreProcedimiento,
            object? parametros,
            Func<DbDataReader, CancellationToken, Task<TResultado?>> mapear,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = new() { EsExitoso = false };

            try
            {
                await using DbCommand comando = await CrearComandoAsync(
                    nombreProcedimiento,
                    parametros,
                    cancellationToken);

                await using DbDataReader lector = await comando.ExecuteReaderAsync(cancellationToken);
                TResultado? resultado = await mapear(lector, cancellationToken);

                respuesta.Datos = resultado;
                respuesta.Mensaje = resultado is null ? "No se encontraron resultados." : "Operación exitosa.";
                respuesta.EsExitoso = resultado is not null;
            }
            catch (Exception ex)
            {
                ManejarExcepcion(ex, nombreProcedimiento, respuesta);
            }

            return respuesta;
        }

        private async Task<DbCommand> CrearComandoAsync(
            string nombreProcedimiento,
            object? parametros,
            CancellationToken cancellationToken)
        {
            await _unidadDeTrabajo.AbrirAsync(cancellationToken);

            DbCommand comando = _unidadDeTrabajo.DbConnection.CreateCommand();
            comando.CommandText = nombreProcedimiento;
            comando.CommandType = CommandType.StoredProcedure;

            if (_unidadDeTrabajo.DbTransaction is not null)
            {
                comando.Transaction = _unidadDeTrabajo.DbTransaction;
            }

            _servicioComandoBaseDatos.AgregarParametros(comando, parametros);
            return comando;
        }

        private void ManejarExcepcion(
            Exception ex,
            string nombreProcedimiento,
            RespuestaProcedimientoAlmacenado respuesta)
        {
            _logService.LogError(
                ex,
                "Error ejecutando procedimiento almacenado {Procedimiento}",
                nombreProcedimiento);

            respuesta.EsExitoso = false;
            respuesta.Mensaje = "Ocurrió un error al ejecutar la operación.";
        }

        private static object? LeerDatosAdicionales(DbDataReader lector)
        {
            Dictionary<string, object?> datos = [];

            for (int i = 0; i < lector.FieldCount; i++)
            {
                string columna = lector.GetName(i);

                if (columna.Equals("EsExitoso", StringComparison.OrdinalIgnoreCase)
                    || columna.Equals("IsSuccess", StringComparison.OrdinalIgnoreCase)
                    || columna.Equals("Mensaje", StringComparison.OrdinalIgnoreCase)
                    || columna.Equals("Message", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                datos[columna] = lector.IsDBNull(i) ? null : lector.GetValue(i);
            }

            if (datos.Count == 0)
            {
                return null;
            }

            return datos.Count == 1 ? datos.First().Value : datos;
        }

        private static string? LeerTexto(DbDataReader lector, params string[] columnas)
        {
            foreach (string columna in columnas)
            {
                if (!TieneColumna(lector, columna))
                {
                    continue;
                }

                object valor = lector[columna];
                return valor == DBNull.Value ? null : Convert.ToString(valor);
            }

            return null;
        }

        private static bool LeerBooleano(DbDataReader lector, params string[] columnas)
        {
            foreach (string columna in columnas)
            {
                if (!TieneColumna(lector, columna))
                {
                    continue;
                }

                object valor = lector[columna];

                if (valor == DBNull.Value)
                {
                    return false;
                }

                if (valor is bool booleano)
                {
                    return booleano;
                }

                if (valor is byte[] bytes)
                {
                    return bytes.Length > 0 && bytes[0] != 0;
                }

                return Convert.ToInt32(valor) != 0;
            }

            return false;
        }

        private static bool TieneColumna(DbDataReader lector, string columna)
        {
            for (int i = 0; i < lector.FieldCount; i++)
            {
                if (lector.GetName(i).Equals(columna, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
