using PruebaTecnica.Api.Interceptores;

namespace PruebaTecnica.Api.Extensiones
{
    public static class SolicitudLogeadorIntermediarioExtension
    {
        public static IApplicationBuilder UsarBadRequestLogeador(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MalaPeticionLogeadorIntermediario>();
        }

        public static IApplicationBuilder UsarSeguridadSolicitudLogeador(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SeguridadErrorLogeadorIntermediario>();
        }
    }
}
