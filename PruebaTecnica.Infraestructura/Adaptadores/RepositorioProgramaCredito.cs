using PruebaTecnica.Aplicacion.DTOs.ProgramasCredito;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Interfaces;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Adaptadores
{
    public sealed class RepositorioProgramaCredito(
        IServicioEjecutarProcedimientoAlmacenado servicioProcedimiento)
        : RepositorioBase, IProgramaCreditoRepositorio
    {
        private readonly IServicioEjecutarProcedimientoAlmacenado _servicioProcedimiento = servicioProcedimiento;

        public async Task<IReadOnlyList<ProgramaCreditoDto>> ObtenerActivosAsync(
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarListadoAsync(
                "ObtenerProgramasCreditoActivos",
                null,
                MapearProgramas,
                cancellationToken);

            return ObtenerDatos<List<ProgramaCreditoDto>>(respuesta) ?? [];
        }

        public async Task<IReadOnlyList<ProgramaCreditoEstudianteDto>> ObtenerPorEstudianteAsync(
            int idEstudiante,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarListadoAsync(
                "ObtenerProgramasCreditoPorEstudiante",
                new
                {
                    p_IdEstudiante = idEstudiante
                },
                MapearProgramasEstudiante,
                cancellationToken);

            return ObtenerDatos<List<ProgramaCreditoEstudianteDto>>(respuesta) ?? [];
        }

        public async Task<ResultadoOperacion<int?>> AdherirAsync(
            int idEstudiante,
            int idProgramaCredito,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "AdherirEstudianteProgramaCredito",
                new
                {
                    p_IdEstudiante = idEstudiante,
                    p_IdProgramaCredito = idProgramaCredito
                },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        private static async Task<List<ProgramaCreditoDto>> MapearProgramas(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            List<ProgramaCreditoDto> programas = [];

            while (await lector.ReadAsync(cancellationToken))
            {
                programas.Add(new ProgramaCreditoDto
                {
                    IdProgramaCredito = LeerEntero(lector, "IdProgramaCredito"),
                    NombrePrograma = LeerTexto(lector, "NombrePrograma") ?? string.Empty,
                    Descripcion = LeerTexto(lector, "Descripcion"),
                    CreditosMaximos = LeerEntero(lector, "CreditosMaximos"),
                    Activo = LeerBooleano(lector, "Activo")
                });
            }

            return programas;
        }

        private static async Task<List<ProgramaCreditoEstudianteDto>> MapearProgramasEstudiante(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            List<ProgramaCreditoEstudianteDto> programas = [];

            while (await lector.ReadAsync(cancellationToken))
            {
                programas.Add(new ProgramaCreditoEstudianteDto
                {
                    IdProgramaCredito = LeerEntero(lector, "IdProgramaCredito"),
                    NombrePrograma = LeerTexto(lector, "NombrePrograma") ?? string.Empty,
                    Descripcion = LeerTexto(lector, "Descripcion"),
                    CreditosMaximos = LeerEntero(lector, "CreditosMaximos"),
                    EsSeleccionado = LeerBooleano(lector, "EsSeleccionado"),
                    IdEstudianteProgramaCredito = LeerEnteroNulable(lector, "IdEstudianteProgramaCredito"),
                    FechaAdhesion = LeerFechaNulable(lector, "FechaAdhesion")
                });
            }

            return programas;
        }

        private static DateTime? LeerFechaNulable(DbDataReader lector, string columna)
        {
            if (!TieneColumna(lector, columna))
            {
                return null;
            }

            object valor = lector[columna];
            return valor == DBNull.Value ? null : Convert.ToDateTime(valor);
        }
    }
}
