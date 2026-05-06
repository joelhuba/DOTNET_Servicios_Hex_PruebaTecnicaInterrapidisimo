using MediatR;
using PruebaTecnica.Aplicacion.CasoDeUso.Materias;
using PruebaTecnica.Aplicacion.DTOs.Materias;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1
{
    public static class OfertasMateriaV1
    {
        public static RouteGroupBuilder MapOfertasMateria(this RouteGroupBuilder group)
        {
            group.MapGet("", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                Respuesta<IReadOnlyList<OfertaMateriaDto>> respuesta = await mediator.Send(
                    new ObtenerOfertasMateriaConsulta(),
                    cancellationToken);

                return Results.Ok(respuesta);
            })
            .WithName("ObtenerOfertasMateriaV1")
            .Produces<Respuesta<IReadOnlyList<OfertaMateriaDto>>>(StatusCodes.Status200OK);

            return group;
        }
    }
}
