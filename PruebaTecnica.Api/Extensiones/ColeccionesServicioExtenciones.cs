using PruebaTecnica.Api.Configuraciones;

namespace PruebaTecnica.Api.Extensiones
{
    public static class ColeccionesServicioExtenciones
    {
        public static IServiceCollection AddCustomCors(this IServiceCollection services, ApiConfiguracion config)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("PoliticaRestrictiva", policy =>
                {
                    string[] origenesPermitidos = config.OrigenesCORSPermitidos ?? Array.Empty<string>();

                    if (origenesPermitidos.Contains("*"))
                    {
                        policy.AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                        return;
                    }

                    policy.WithOrigins(origenesPermitidos)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}
