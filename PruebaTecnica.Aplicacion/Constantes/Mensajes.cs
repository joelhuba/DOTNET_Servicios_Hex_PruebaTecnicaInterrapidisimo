namespace PruebaTecnica.Aplicacion.Constantes
{
    public class Mensajes
    {

        public const string ErrorGeneral = "Se han producido uno o más errores de validación";
        public const string ConsultaExitosa = "Consulta Exitosa";

        #region
        public static string Requerido(string campo) => $"El campo '{campo}' es obligatorio.";

        public static string ElementoInvalido(string campo) => $"La lista '{campo}' contiene elementos inválidos (deben ser ids mayores a 0).";
        #endregion
    }
}
