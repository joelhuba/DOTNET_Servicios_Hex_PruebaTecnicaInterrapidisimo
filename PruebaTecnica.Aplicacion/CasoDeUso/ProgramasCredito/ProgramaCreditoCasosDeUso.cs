using FluentValidation;
using MediatR;
using PruebaTecnica.Aplicacion.DTOs.ProgramasCredito;
using PruebaTecnica.Aplicacion.Envoltorios;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.CasoDeUso.ProgramasCredito
{
    public sealed record ObtenerProgramasCreditoConsulta : IRequest<Respuesta<IReadOnlyList<ProgramaCreditoDto>>>;

    public sealed record ObtenerProgramasCreditoPorEstudianteConsulta(int IdEstudiante)
        : IRequest<Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>>>;

    public sealed record AdherirEstudianteProgramaCreditoComando(int IdEstudiante, int IdProgramaCredito)
        : IRequest<Respuesta<int?>>;

    public sealed class ObtenerProgramasCreditoPorEstudianteConsultaValidador
        : AbstractValidator<ObtenerProgramasCreditoPorEstudianteConsulta>
    {
        public ObtenerProgramasCreditoPorEstudianteConsultaValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
        }
    }

    public sealed class AdherirEstudianteProgramaCreditoComandoValidador
        : AbstractValidator<AdherirEstudianteProgramaCreditoComando>
    {
        public AdherirEstudianteProgramaCreditoComandoValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
            RuleFor(x => x.IdProgramaCredito).GreaterThan(0);
        }
    }

    public sealed class ObtenerProgramasCreditoManejador(IProgramaCreditoRepositorio repositorio)
        : IRequestHandler<ObtenerProgramasCreditoConsulta, Respuesta<IReadOnlyList<ProgramaCreditoDto>>>
    {
        public async Task<Respuesta<IReadOnlyList<ProgramaCreditoDto>>> Handle(
            ObtenerProgramasCreditoConsulta request,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<ProgramaCreditoDto> programas = await repositorio.ObtenerActivosAsync(cancellationToken);
            return Respuesta<IReadOnlyList<ProgramaCreditoDto>>.Ok(programas, "Consulta exitosa.");
        }
    }

    public sealed class ObtenerProgramasCreditoPorEstudianteManejador(IProgramaCreditoRepositorio repositorio)
        : IRequestHandler<
            ObtenerProgramasCreditoPorEstudianteConsulta,
            Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>>>
    {
        public async Task<Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>>> Handle(
            ObtenerProgramasCreditoPorEstudianteConsulta request,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<ProgramaCreditoEstudianteDto> programas = await repositorio.ObtenerPorEstudianteAsync(
                request.IdEstudiante,
                cancellationToken);

            return Respuesta<IReadOnlyList<ProgramaCreditoEstudianteDto>>.Ok(programas, "Consulta exitosa.");
        }
    }

    public sealed class AdherirEstudianteProgramaCreditoManejador(IProgramaCreditoRepositorio repositorio)
        : IRequestHandler<AdherirEstudianteProgramaCreditoComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(
            AdherirEstudianteProgramaCreditoComando request,
            CancellationToken cancellationToken)
        {
            ResultadoOperacion<int?> resultado = await repositorio.AdherirAsync(
                request.IdEstudiante,
                request.IdProgramaCredito,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }
}
