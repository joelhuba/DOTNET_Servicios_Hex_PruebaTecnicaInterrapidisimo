using System.Text.Json.Serialization;

namespace PruebaTecnica.Aplicacion.Envoltorios
{
    public sealed class Respuesta<T>
    {
        public Respuesta()
        {
            OperacionExitosa = true;
            Mensaje = string.Empty;
            Errores = [];
            Resultado = default;
        }

        public Respuesta(T? datos, string? mensaje = null)
        {
            OperacionExitosa = true;
            Mensaje = mensaje;
            Errores = [];
            Resultado = datos;
        }

        public Respuesta(string mensaje)
        {
            OperacionExitosa = false;
            Mensaje = mensaje;
            Errores = [];
            Resultado = default;
        }

        public static Respuesta<T> Ok(T? datos, string? mensaje = null) => new(datos, mensaje);

        public static Respuesta<T> Fail(string mensaje, IEnumerable<string>? errores = null) =>
            new(mensaje)
            {
                OperacionExitosa = false,
                Mensaje = mensaje,
                Errores = errores is null ? [] : new(errores),
                Resultado = default
            };

        [JsonPropertyName("operacionExitosa")]
        public bool OperacionExitosa { get; set; }

        [JsonPropertyName("mensaje")]
        public string? Mensaje { get; set; }

        [JsonPropertyName("errores")]
        public List<string> Errores { get; set; }

        [JsonPropertyName("resultado")]
        public T? Resultado { get; set; }

        public static implicit operator Respuesta<T>(T value) => new(value);
    }
}
