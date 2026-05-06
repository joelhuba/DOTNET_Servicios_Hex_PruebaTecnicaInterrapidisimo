using PruebaTecnica.Aplicacion.DTOs.Estudiantes;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Interfaces;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Adaptadores
{
    public sealed class RepositorioEstudiante(
        IServicioEjecutarProcedimientoAlmacenado servicioProcedimiento)
        : RepositorioBase, IEstudianteRepositorio
    {
        private readonly IServicioEjecutarProcedimientoAlmacenado _servicioProcedimiento = servicioProcedimiento;

        public async Task<ResultadoOperacion<int?>> CrearAsync(
            CrearEstudianteSolicitud solicitud,
            byte[] contrasenaHash,
            byte[] contrasenaSalt,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "CrearEstudiante",
                new
                {
                    p_Nombres = solicitud.Nombres,
                    p_Apellidos = solicitud.Apellidos,
                    p_NumeroDocumento = solicitud.NumeroDocumento,
                    p_Correo = solicitud.Correo,
                    p_ContrasenaHash = contrasenaHash,
                    p_ContrasenaSalt = contrasenaSalt
                },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        public async Task<ResultadoOperacion<int?>> ActualizarAsync(
            int idEstudiante,
            ActualizarEstudianteSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "ActualizarEstudiante",
                new
                {
                    p_IdEstudiante = idEstudiante,
                    p_Nombres = solicitud.Nombres,
                    p_Apellidos = solicitud.Apellidos,
                    p_NumeroDocumento = solicitud.NumeroDocumento,
                    p_Correo = solicitud.Correo
                },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        public async Task<ResultadoOperacion<int?>> DesactivarAsync(
            int idEstudiante,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "DesactivarEstudiante",
                new { p_IdEstudiante = idEstudiante },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        public async Task<IReadOnlyList<EstudianteResumenDto>> ObtenerTodosAsync(
            int idEstudianteActual,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarListadoAsync(
                "ObtenerTodosEstudiantes",
                new { p_IdEstudiante = idEstudianteActual },
                MapearEstudiantes,
                cancellationToken);

            return ObtenerDatos<List<EstudianteResumenDto>>(respuesta) ?? [];
        }

        public async Task<EstudianteCredencialesDto?> ObtenerCredencialesAsync(
            string correo,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarObjetoAsync(
                "AutenticacionEstudiante",
                new { p_Correo = correo },
                MapearCredenciales,
                cancellationToken);

            return ObtenerDatos<EstudianteCredencialesDto>(respuesta);
        }

        private static async Task<List<EstudianteResumenDto>> MapearEstudiantes(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            List<EstudianteResumenDto> estudiantes = [];

            while (await lector.ReadAsync(cancellationToken))
            {
                estudiantes.Add(new EstudianteResumenDto
                {
                    IdEstudiante = LeerEntero(lector, "IdEstudiante"),
                    Nombres = LeerTexto(lector, "Nombres") ?? string.Empty,
                    Apellidos = LeerTexto(lector, "Apellidos") ?? string.Empty,
                    Correo = LeerTexto(lector, "Correo") ?? string.Empty,
                    FechaRegistro = LeerFecha(lector, "FechaRegistro"),
                    ProgramaCredito = LeerTexto(lector, "ProgramaCredito"),
                    MateriasSeleccionadas = LeerEntero(lector, "MateriasSeleccionadas")
                });
            }

            return estudiantes;
        }

        private static async Task<EstudianteCredencialesDto?> MapearCredenciales(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            if (!await lector.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new EstudianteCredencialesDto
            {
                IdEstudiante = LeerEntero(lector, "IdEstudiante"),
                Nombres = LeerTexto(lector, "Nombres") ?? string.Empty,
                Apellidos = LeerTexto(lector, "Apellidos") ?? string.Empty,
                Correo = LeerTexto(lector, "Correo") ?? string.Empty,
                ContrasenaHash = LeerBytes(lector, "ContrasenaHash"),
                ContrasenaSalt = LeerBytes(lector, "ContrasenaSalt"),
                Activo = LeerBooleano(lector, "Activo")
            };
        }
    }
}
