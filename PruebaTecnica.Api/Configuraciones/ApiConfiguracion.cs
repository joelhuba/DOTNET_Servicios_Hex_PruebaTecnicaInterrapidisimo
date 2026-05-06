namespace PruebaTecnica.Api.Configuraciones
{
    public class ApiConfiguracion
    {
        public required string OtelLogsEndpoint { get; init; }
        public required string OtelTracesEndpoint { get; init; }
        public required string OtelHeaders { get; init; }
        public required string NombreServicio { get; init; }
        public required string[] OrigenesCORSPermitidos { get; init; }
        public required string JwtClaveSecreta { get; init; }
        public required string JwtEmisor { get; init; }
        public required string JwtAudiencia { get; init; }
        public required int JwtExpiracionMinutos { get; init; }

        public bool TelemetriaConfigurada =>
            !string.IsNullOrWhiteSpace(OtelLogsEndpoint)
            && !string.IsNullOrWhiteSpace(OtelTracesEndpoint)
            && !string.IsNullOrWhiteSpace(OtelHeaders);
    }
}
