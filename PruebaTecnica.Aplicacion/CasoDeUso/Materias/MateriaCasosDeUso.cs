using FluentValidation;
using MediatR;
using PruebaTecnica.Aplicacion.DTOs.Materias;
using PruebaTecnica.Aplicacion.Envoltorios;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Materias
{
    public sealed record ObtenerOfertasMateriaConsulta : IRequest<Respuesta<IReadOnlyList<OfertaMateriaDto>>>;

    public sealed record SeleccionarMateriaComando(int IdEstudiante, int IdOfertaMateria) : IRequest<Respuesta<int?>>;

    public sealed record EliminarSeleccionMateriaComando(int IdEstudiante, int IdEstudianteMateria)
        : IRequest<Respuesta<int?>>;

    public sealed record ObtenerMateriasActualesEstudianteConsulta(int IdEstudiante)
        : IRequest<Respuesta<MateriasActualesEstudianteDto>>;

    public sealed record ObtenerCompanierosClaseConsulta(int IdEstudiante, int IdOfertaMateria)
        : IRequest<Respuesta<IReadOnlyList<CompanieroClaseDto>>>;

    public sealed class SeleccionarMateriaComandoValidador : AbstractValidator<SeleccionarMateriaComando>
    {
        public SeleccionarMateriaComandoValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
            RuleFor(x => x.IdOfertaMateria).GreaterThan(0);
        }
    }

    public sealed class EliminarSeleccionMateriaComandoValidador : AbstractValidator<EliminarSeleccionMateriaComando>
    {
        public EliminarSeleccionMateriaComandoValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
            RuleFor(x => x.IdEstudianteMateria).GreaterThan(0);
        }
    }

    public sealed class ObtenerMateriasActualesEstudianteConsultaValidador
        : AbstractValidator<ObtenerMateriasActualesEstudianteConsulta>
    {
        public ObtenerMateriasActualesEstudianteConsultaValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
        }
    }

    public sealed class ObtenerCompanierosClaseConsultaValidador : AbstractValidator<ObtenerCompanierosClaseConsulta>
    {
        public ObtenerCompanierosClaseConsultaValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
            RuleFor(x => x.IdOfertaMateria).GreaterThan(0);
        }
    }

    public sealed class ObtenerOfertasMateriaManejador(IMateriaRepositorio repositorio)
        : IRequestHandler<ObtenerOfertasMateriaConsulta, Respuesta<IReadOnlyList<OfertaMateriaDto>>>
    {
        public async Task<Respuesta<IReadOnlyList<OfertaMateriaDto>>> Handle(
            ObtenerOfertasMateriaConsulta request,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<OfertaMateriaDto> ofertas = await repositorio.ObtenerOfertasActivasAsync(cancellationToken);
            return Respuesta<IReadOnlyList<OfertaMateriaDto>>.Ok(ofertas, "Consulta exitosa.");
        }
    }

    public sealed class SeleccionarMateriaManejador(IMateriaRepositorio repositorio)
        : IRequestHandler<SeleccionarMateriaComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(SeleccionarMateriaComando request, CancellationToken cancellationToken)
        {
            ResultadoOperacion<int?> resultado = await repositorio.SeleccionarAsync(
                request.IdEstudiante,
                request.IdOfertaMateria,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }

    public sealed class EliminarSeleccionMateriaManejador(IMateriaRepositorio repositorio)
        : IRequestHandler<EliminarSeleccionMateriaComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(
            EliminarSeleccionMateriaComando request,
            CancellationToken cancellationToken)
        {
            ResultadoOperacion<int?> resultado = await repositorio.EliminarSeleccionAsync(
                request.IdEstudiante,
                request.IdEstudianteMateria,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }

    public sealed class ObtenerMateriasActualesEstudianteManejador(IMateriaRepositorio repositorio)
        : IRequestHandler<ObtenerMateriasActualesEstudianteConsulta, Respuesta<MateriasActualesEstudianteDto>>
    {
        public async Task<Respuesta<MateriasActualesEstudianteDto>> Handle(
            ObtenerMateriasActualesEstudianteConsulta request,
            CancellationToken cancellationToken)
        {
            MateriasActualesEstudianteDto materias = await repositorio.ObtenerActualesEstudianteAsync(
                request.IdEstudiante,
                cancellationToken);

            return Respuesta<MateriasActualesEstudianteDto>.Ok(materias, "Consulta exitosa.");
        }
    }

    public sealed class ObtenerCompanierosClaseManejador(IMateriaRepositorio repositorio)
        : IRequestHandler<ObtenerCompanierosClaseConsulta, Respuesta<IReadOnlyList<CompanieroClaseDto>>>
    {
        public async Task<Respuesta<IReadOnlyList<CompanieroClaseDto>>> Handle(
            ObtenerCompanierosClaseConsulta request,
            CancellationToken cancellationToken)
        {
            ResultadoCompanierosClaseDto resultado = await repositorio.ObtenerCompanierosAsync(
                request.IdEstudiante,
                request.IdOfertaMateria,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<IReadOnlyList<CompanieroClaseDto>>.Ok(resultado.Companieros, resultado.Mensaje)
                : Respuesta<IReadOnlyList<CompanieroClaseDto>>.Fail(resultado.Mensaje);
        }
    }
}
