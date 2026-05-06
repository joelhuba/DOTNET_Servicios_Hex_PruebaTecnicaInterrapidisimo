using MediatR;
using PruebaTecnica.Aplicacion.CasoDeUso.ProgramasCredito;
using PruebaTecnica.Aplicacion.DTOs.ProgramasCredito;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1
{
    public static class ProgramasCreditoV1
    {
        public static RouteGroupBuilder MapProgramasCredito(this RouteGroupBuilder group)
        {
            group.MapGet("", async (IMediator mediator, CancellationToken cancellationToken) =>
            {
                Respuesta<IReadOnlyList<ProgramaCreditoDto>> respuesta = await mediator.Send(
                    new ObtenerProgramasCreditoConsulta(),
                    cancellationToken);

                return Results.Ok(respuesta);
            })
            .WithName("ObtenerProgramasCreditoV1")
            .Produces<Respuesta<IReadOnlyList<ProgramaCreditoDto>>>(StatusCodes.Status200OK);

            return group;
        }
    }
}
