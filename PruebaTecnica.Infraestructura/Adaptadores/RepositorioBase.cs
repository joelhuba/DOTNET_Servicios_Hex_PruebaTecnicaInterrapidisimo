using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Envoltorios;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Adaptadores
{
    public abstract class RepositorioBase
    {
        protected static ResultadoOperacion<int?> ConvertirResultadoOperacion(
            RespuestaProcedimientoAlmacenado respuesta)
        {
            int? valor = ConvertirEnteroNulable(respuesta.Datos);
            string mensaje = respuesta.Mensaje
                ?? (respuesta.EsExitoso ? "Operación exitosa." : "La operación no pudo completarse.");

            return respuesta.EsExitoso
                ? ResultadoOperacion<int?>.Exitoso(valor, mensaje)
                : ResultadoOperacion<int?>.Fallido(mensaje, valor);
        }

        protected static T? ObtenerDatos<T>(RespuestaProcedimientoAlmacenado respuesta)
        {
            return respuesta.Datos is T datos ? datos : default;
        }

        protected static bool TieneColumna(DbDataReader lector, string columna)
        {
            for (int i = 0; i < lector.FieldCount; i++)
            {
                if (string.Equals(lector.GetName(i), columna, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        protected static int LeerEntero(DbDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? 0 : Convert.ToInt32(valor);
        }

        protected static int? LeerEnteroNulable(DbDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? null : Convert.ToInt32(valor);
        }

        protected static string? LeerTexto(DbDataReader lector, params string[] columnas)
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

        protected static DateTime LeerFecha(DbDataReader lector, string columna)
        {
            object valor = lector[columna];
            return valor == DBNull.Value ? default : Convert.ToDateTime(valor);
        }

        protected static bool LeerBooleano(DbDataReader lector, params string[] columnas)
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

        protected static byte[] LeerBytes(DbDataReader lector, string columna)
        {
            object valor = lector[columna];

            if (valor == DBNull.Value)
            {
                return [];
            }

            return valor is byte[] bytes ? bytes : (byte[])valor;
        }

        private static int? ConvertirEnteroNulable(object? valor)
        {
            if (valor is null || valor == DBNull.Value)
            {
                return null;
            }

            if (valor is Dictionary<string, object?> diccionario && diccionario.Count == 1)
            {
                return ConvertirEnteroNulable(diccionario.First().Value);
            }

            return Convert.ToInt32(valor);
        }
    }
}
