using MediatR;
using PruebaTecnica.Api.Seguridad;
using PruebaTecnica.Aplicacion.CasoDeUso.Estudiantes;
using PruebaTecnica.Aplicacion.CasoDeUso.Materias;
using PruebaTecnica.Aplicacion.CasoDeUso.ProgramasCredito;
using PruebaTecnica.Aplicacion.DTOs.Estudiantes;
using PruebaTecnica.Aplicacion.DTOs.Materias;
using PruebaTecnica.Aplicacion.DTOs.ProgramasCredito;
using PruebaTecnica.Aplicacion.Envoltorios;

namespace PruebaTecnica.Api.Controladores.V1
{
    public static class EstudiantesV1
    {
        public static RouteGroupBuilder MapEstudiantes(this RouteGroupBuilder group)
        {
            group.MapPost("", async (
                CrearEstudianteSolicitud solicitud,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                Respuesta<int?> respuesta = await mediator.Send(
                    new CrearEstudianteComando(solicitud),
                    cancellationToken);

                return Responder(respuesta);
            })
            .AllowAnonymous()
            .WithName("CrearEstudianteV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest);

            group.MapPost("autenticacion", async (
                AutenticarEstudianteSolicitud solicitud,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                Respuesta<AutenticacionEstudianteDto> respuesta = await mediator.Send(
                    new AutenticarEstudianteConsulta(solicitud),
                    cancellationToken);

                return Responder(respuesta);
            })
            .AllowAnonymous()
            .WithName("AutenticarEstudianteV1")
            .Produces<Respuesta<AutenticacionEstudianteDto>>(StatusCodes.Status200OK)
            .Produces<Respuesta<AutenticacionEstudianteDto>>(StatusCodes.Status400BadRequest);

            group.MapPut("{idEstudiante:int}", async (
                int idEstudiante,
                ActualizarEstudianteSolicitud solicitud,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                IResult? validacion = ValidarIdentidadEstudiante(httpContext, idEstudiante);
                if (validacion is not null) return validacion;

                Respuesta<int?> respuesta = await mediator.Send(
                    new ActualizarEstudianteComando(idEstudiante, solicitud),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("ActualizarEstudianteV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            group.MapDelete("{idEstudiante:int}", async (
                int idEstudiante,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                IResult? validacion = ValidarIdentidadEstudiante(httpContext, idEstudiante);
                if (validacion is not null) return validacion;

                Respuesta<int?> respuesta = await mediator.Send(
                    new DesactivarEstudianteComando(idEstudiante),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("DesactivarEstudianteV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            group.MapGet("", async (
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                int? idEstudianteActual = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);
                if (!idEstudianteActual.HasValue) return Results.Unauthorized();

                Respuesta<IReadOnlyList<EstudianteResumenDto>> respuesta = await mediator.Send(
                    new ObtenerEstudiantesConsulta(idEstudianteActual.Value),
                    cancellationToken);

                return Results.Ok(respuesta);
            })
            .RequireAuthorization()
            .WithName("ObtenerEstudiantesV1")
            .Produces<Respuesta<IReadOnlyList<EstudianteResumenDto>>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("programas-credito", async (
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                int? idEstudiante = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);
                if (!idEstudiante.HasValue) return Results.Unauthorized();

                Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>> respuesta = await mediator.Send(
                    new ObtenerProgramasCreditoPorEstudianteConsulta(idEstudiante.Value),
                    cancellationToken);

                return Results.Ok(respuesta);
            })
            .RequireAuthorization()
            .WithName("ObtenerProgramasCreditoPorEstudianteV1")
            .Produces<Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("programas-credito", async (
                AdherirProgramaCreditoSolicitud solicitud,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                int? idEstudiante = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);
                if (!idEstudiante.HasValue) return Results.Unauthorized();

                Respuesta<int?> respuesta = await mediator.Send(
                    new AdherirEstudianteProgramaCreditoComando(
                        idEstudiante.Value,
                        solicitud.IdProgramaCredito),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("AdherirEstudianteProgramaCreditoV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

            group.MapGet("materias", async (
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                int? idEstudiante = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);
                if (!idEstudiante.HasValue) return Results.Unauthorized();

                Respuesta<MateriasActualesEstudianteDto> respuesta = await mediator.Send(
                    new ObtenerMateriasActualesEstudianteConsulta(idEstudiante.Value),
                    cancellationToken);

                return Results.Ok(respuesta);
            })
            .RequireAuthorization()
            .WithName("ObtenerMateriasActualesEstudianteV1")
            .Produces<Respuesta<MateriasActualesEstudianteDto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

            group.MapPost("materias", async (
                SeleccionarMateriaSolicitud solicitud,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                int? idEstudiante = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);
                if (!idEstudiante.HasValue) return Results.Unauthorized();

                Respuesta<int?> respuesta = await mediator.Send(
                    new SeleccionarMateriaComando(
                        idEstudiante.Value,
                        solicitud.IdOfertaMateria),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("SeleccionarMateriaV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

            group.MapDelete("{idEstudiante:int}/materias/{idEstudianteMateria:int}", async (
                int idEstudiante,
                int idEstudianteMateria,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                IResult? validacion = ValidarIdentidadEstudiante(httpContext, idEstudiante);
                if (validacion is not null) return validacion;

                Respuesta<int?> respuesta = await mediator.Send(
                    new EliminarSeleccionMateriaComando(idEstudiante, idEstudianteMateria),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("EliminarSeleccionMateriaV1")
            .Produces<Respuesta<int?>>(StatusCodes.Status200OK)
            .Produces<Respuesta<int?>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            group.MapGet("{idEstudiante:int}/materias/{idOfertaMateria:int}/companieros", async (
                int idEstudiante,
                int idOfertaMateria,
                HttpContext httpContext,
                IMediator mediator,
                CancellationToken cancellationToken) =>
            {
                IResult? validacion = ValidarIdentidadEstudiante(httpContext, idEstudiante);
                if (validacion is not null) return validacion;

                Respuesta<IReadOnlyList<CompanieroClaseDto>> respuesta = await mediator.Send(
                    new ObtenerCompanierosClaseConsulta(idEstudiante, idOfertaMateria),
                    cancellationToken);

                return Responder(respuesta);
            })
            .RequireAuthorization()
            .WithName("ObtenerCompanierosClaseV1")
            .Produces<Respuesta<IReadOnlyList<CompanieroClaseDto>>>(StatusCodes.Status200OK)
            .Produces<Respuesta<IReadOnlyList<CompanieroClaseDto>>>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

            return group;
        }

        private static IResult? ValidarIdentidadEstudiante(HttpContext httpContext, int idEstudianteRuta)
        {
            int? idEstudianteToken = ClaimsEstudianteHelper.ObtenerIdEstudiante(httpContext);

            if (!idEstudianteToken.HasValue)
            {
                return Results.Unauthorized();
            }

            return idEstudianteToken.Value == idEstudianteRuta
                ? null
                : Results.Forbid();
        }

        private static IResult Responder<T>(Respuesta<T> respuesta)
        {
            return respuesta.OperacionExitosa
                ? Results.Ok(respuesta)
                : Results.BadRequest(respuesta);
        }
    }
}
