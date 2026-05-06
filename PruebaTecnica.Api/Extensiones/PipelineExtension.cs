namespace PruebaTecnica.Api.Extensiones
{
    public static class PipelineExtension
    {
        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            app.UsarManejadorIntermediarioErrores();
            app.UsarSeguridadSolicitudLogeador();
            app.UsarRegistradorContextoIntermediario();
            app.UsarBadRequestLogeador();

            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseCors("PoliticaRestrictiva");

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            RouteGroupBuilder apiGroup = app.MapGroup("/api");
            apiGroup.MapearTodasLasVersionesControlador("HealthCheck");
            apiGroup.MapearTodasLasVersionesControlador("Estudiantes");
            apiGroup.MapearTodasLasVersionesControlador("OfertasMateria");
            apiGroup.MapearTodasLasVersionesControlador("ProgramasCredito");
            return app;
        }
    }
}
