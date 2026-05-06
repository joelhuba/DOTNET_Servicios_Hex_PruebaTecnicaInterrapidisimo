namespace PruebaTecnica.Api.Controladores.V1
{
    public static class HealthCheckV1
    {
        public static RouteGroupBuilder MapHealthCheck(this RouteGroupBuilder group)
        {
            group.MapGet("", () => Results.Ok(new
            {
                estado = "OK",
                servicio = "PruebaTecnica",
                fecha = DateTime.UtcNow
            }))
            .WithName("HealthCheckV1")
            .Produces(StatusCodes.Status200OK);

            return group;
        }
    }
}
