using PruebaTecnica.Api.Excepciones;

namespace PruebaTecnica.Api.Configuraciones
{
    public static class InyeccionDependencias
    {
        public static ApiConfiguracion InstanciarConfiguracionApi(this IServiceCollection servicios)
        {
            ApiConfiguracion configuracion = new()
            {
                OtelLogsEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT_LOGS")
                ?? throw new VariableApiNoConfigurada("OTEL_EXPORTER_OTLP_ENDPOINT_LOGS"),
                OtelTracesEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT_TRACES")
                ?? throw new VariableApiNoConfigurada("OTEL_EXPORTER_OTLP_ENDPOINT_TRACES"),
                OtelHeaders = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_HEADERS")
                ?? throw new VariableApiNoConfigurada("OTEL_EXPORTER_OTLP_HEADERS"),
                NombreServicio = Environment.GetEnvironmentVariable("NOMBRE_SERVICIO")
                ?? throw new VariableApiNoConfigurada("NOMBRE_SERVICIO"),
                OrigenesCORSPermitidos = Environment.GetEnvironmentVariable("ORIGENES_CORS_PERMITIDOS")?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                ?? throw new VariableApiNoConfigurada("ORIGENES_CORS_PERMITIDOS"),
                JwtClaveSecreta = Environment.GetEnvironmentVariable("JWT_CLAVE_SECRETA")
                ?? throw new VariableApiNoConfigurada("JWT_CLAVE_SECRETA"),
                JwtEmisor = Environment.GetEnvironmentVariable("JWT_EMISOR")
                ?? throw new VariableApiNoConfigurada("JWT_EMISOR"),
                JwtAudiencia = Environment.GetEnvironmentVariable("JWT_AUDIENCIA")
                ?? throw new VariableApiNoConfigurada("JWT_AUDIENCIA"),
                JwtExpiracionMinutos = ObtenerEntero("JWT_EXPIRACION_MINUTOS")
            };

            if (configuracion.JwtClaveSecreta.Length < 32)
            {
                throw new VariableApiNoConfigurada("JWT_CLAVE_SECRETA debe tener minimo 32 caracteres");
            }

            servicios.AddSingleton(configuracion);
            return configuracion;

        }

        private static int ObtenerEntero(string nombre)
        {
            string valor = Environment.GetEnvironmentVariable(nombre)
                ?? throw new VariableApiNoConfigurada(nombre);

            return int.TryParse(valor, out int resultado) && resultado > 0
                ? resultado
                : throw new VariableApiNoConfigurada(nombre);
        }
    }
}
