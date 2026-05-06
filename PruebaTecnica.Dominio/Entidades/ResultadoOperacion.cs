namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class ResultadoOperacion<T>
    {
        public bool EsExitoso { get; init; }
        public required string Mensaje { get; init; }
        public T? Valor { get; init; }

        public static ResultadoOperacion<T> Exitoso(T? valor, string mensaje) =>
            new()
            {
                EsExitoso = true,
                Mensaje = mensaje,
                Valor = valor
            };

        public static ResultadoOperacion<T> Fallido(string mensaje, T? valor = default) =>
            new()
            {
                EsExitoso = false,
                Mensaje = mensaje,
                Valor = valor
            };
    }
}
