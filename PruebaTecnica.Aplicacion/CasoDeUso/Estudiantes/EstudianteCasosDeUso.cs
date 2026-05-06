using FluentValidation;
using MediatR;
using PruebaTecnica.Aplicacion.DTOs.Estudiantes;
using PruebaTecnica.Aplicacion.Envoltorios;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;

namespace PruebaTecnica.Aplicacion.CasoDeUso.Estudiantes
{
    public sealed record CrearEstudianteComando(CrearEstudianteSolicitud Solicitud) : IRequest<Respuesta<int?>>;

    public sealed record ActualizarEstudianteComando(int IdEstudiante, ActualizarEstudianteSolicitud Solicitud)
        : IRequest<Respuesta<int?>>;

    public sealed record DesactivarEstudianteComando(int IdEstudiante) : IRequest<Respuesta<int?>>;

    public sealed record AutenticarEstudianteConsulta(AutenticarEstudianteSolicitud Solicitud)
        : IRequest<Respuesta<AutenticacionEstudianteDto>>;

    public sealed record ObtenerEstudiantesConsulta(int IdEstudianteActual)
        : IRequest<Respuesta<IReadOnlyList<EstudianteResumenDto>>>;

    public sealed class CrearEstudianteComandoValidador : AbstractValidator<CrearEstudianteComando>
    {
        public CrearEstudianteComandoValidador()
        {
            RuleFor(x => x.Solicitud.Nombres).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Solicitud.Apellidos).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Solicitud.NumeroDocumento).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Solicitud.Correo).NotEmpty().EmailAddress().MaximumLength(150);
            RuleFor(x => x.Solicitud.Contrasena).NotEmpty().MinimumLength(6).MaximumLength(100);
        }
    }

    public sealed class ActualizarEstudianteComandoValidador : AbstractValidator<ActualizarEstudianteComando>
    {
        public ActualizarEstudianteComandoValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
            RuleFor(x => x.Solicitud.Nombres).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Solicitud.Apellidos).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Solicitud.NumeroDocumento).NotEmpty().MaximumLength(30);
            RuleFor(x => x.Solicitud.Correo).NotEmpty().EmailAddress().MaximumLength(150);
        }
    }

    public sealed class DesactivarEstudianteComandoValidador : AbstractValidator<DesactivarEstudianteComando>
    {
        public DesactivarEstudianteComandoValidador()
        {
            RuleFor(x => x.IdEstudiante).GreaterThan(0);
        }
    }

    public sealed class AutenticarEstudianteConsultaValidador : AbstractValidator<AutenticarEstudianteConsulta>
    {
        public AutenticarEstudianteConsultaValidador()
        {
            RuleFor(x => x.Solicitud.Correo).NotEmpty().EmailAddress().MaximumLength(150);
            RuleFor(x => x.Solicitud.Contrasena).NotEmpty().MaximumLength(100);
        }
    }

    public sealed class ObtenerEstudiantesConsultaValidador : AbstractValidator<ObtenerEstudiantesConsulta>
    {
        public ObtenerEstudiantesConsultaValidador()
        {
            RuleFor(x => x.IdEstudianteActual).GreaterThan(0);
        }
    }

    public sealed class CrearEstudianteManejador(
        IEstudianteRepositorio repositorio,
        IServicioContrasena servicioContrasena)
        : IRequestHandler<CrearEstudianteComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(CrearEstudianteComando request, CancellationToken cancellationToken)
        {
            (byte[] hash, byte[] salt) = servicioContrasena.CrearHash(request.Solicitud.Contrasena);

            ResultadoOperacion<int?> resultado = await repositorio.CrearAsync(
                request.Solicitud,
                hash,
                salt,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }

    public sealed class ActualizarEstudianteManejador(IEstudianteRepositorio repositorio)
        : IRequestHandler<ActualizarEstudianteComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(ActualizarEstudianteComando request, CancellationToken cancellationToken)
        {
            ResultadoOperacion<int?> resultado = await repositorio.ActualizarAsync(
                request.IdEstudiante,
                request.Solicitud,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }

    public sealed class DesactivarEstudianteManejador(IEstudianteRepositorio repositorio)
        : IRequestHandler<DesactivarEstudianteComando, Respuesta<int?>>
    {
        public async Task<Respuesta<int?>> Handle(DesactivarEstudianteComando request, CancellationToken cancellationToken)
        {
            ResultadoOperacion<int?> resultado = await repositorio.DesactivarAsync(
                request.IdEstudiante,
                cancellationToken);

            return resultado.EsExitoso
                ? Respuesta<int?>.Ok(resultado.Valor, resultado.Mensaje)
                : Respuesta<int?>.Fail(resultado.Mensaje);
        }
    }

    public sealed class AutenticarEstudianteManejador(
        IEstudianteRepositorio repositorio,
        IServicioContrasena servicioContrasena,
        IServicioTokenEstudiante servicioToken)
        : IRequestHandler<AutenticarEstudianteConsulta, Respuesta<AutenticacionEstudianteDto>>
    {
        public async Task<Respuesta<AutenticacionEstudianteDto>> Handle(
            AutenticarEstudianteConsulta request,
            CancellationToken cancellationToken)
        {
            EstudianteCredencialesDto? estudiante = await repositorio.ObtenerCredencialesAsync(
                request.Solicitud.Correo,
                cancellationToken);

            if (estudiante is null || !estudiante.Activo)
            {
                return Respuesta<AutenticacionEstudianteDto>.Fail("Credenciales invalidas.");
            }

            bool contrasenaValida = servicioContrasena.Verificar(
                request.Solicitud.Contrasena,
                estudiante.ContrasenaHash,
                estudiante.ContrasenaSalt);

            if (!contrasenaValida)
            {
                return Respuesta<AutenticacionEstudianteDto>.Fail("Credenciales invalidas.");
            }

            EstudianteAutenticadoDto autenticado = new()
            {
                IdEstudiante = estudiante.IdEstudiante,
                Nombres = estudiante.Nombres,
                Apellidos = estudiante.Apellidos,
                Correo = estudiante.Correo
            };

            TokenEstudianteGeneradoDto token = servicioToken.GenerarToken(autenticado);

            AutenticacionEstudianteDto respuesta = new()
            {
                Token = token.Token,
                ExpiraEn = token.ExpiraEn
            };

            return Respuesta<AutenticacionEstudianteDto>.Ok(respuesta, "Autenticacion exitosa.");
        }
    }

    public sealed class ObtenerEstudiantesManejador(IEstudianteRepositorio repositorio)
        : IRequestHandler<ObtenerEstudiantesConsulta, Respuesta<IReadOnlyList<EstudianteResumenDto>>>
    {
        public async Task<Respuesta<IReadOnlyList<EstudianteResumenDto>>> Handle(
            ObtenerEstudiantesConsulta request,
            CancellationToken cancellationToken)
        {
            IReadOnlyList<EstudianteResumenDto> estudiantes = await repositorio.ObtenerTodosAsync(
                request.IdEstudianteActual,
                cancellationToken);

            return Respuesta<IReadOnlyList<EstudianteResumenDto>>.Ok(estudiantes, "Consulta exitosa.");
        }
    }
}
