using PruebaTecnica.Aplicacion.DTOs.Materias;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Dominio.Entidades;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Interfaces;
using System.Data.Common;

namespace PruebaTecnica.Infraestructura.Adaptadores
{
    public sealed class RepositorioMateria(
        IServicioEjecutarProcedimientoAlmacenado servicioProcedimiento)
        : RepositorioBase, IMateriaRepositorio
    {
        private readonly IServicioEjecutarProcedimientoAlmacenado _servicioProcedimiento = servicioProcedimiento;

        public async Task<IReadOnlyList<OfertaMateriaDto>> ObtenerOfertasActivasAsync(
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarListadoAsync(
                "ObtenerOfertasMateriaActivas",
                null,
                MapearOfertas,
                cancellationToken);

            return ObtenerDatos<List<OfertaMateriaDto>>(respuesta) ?? [];
        }

        public async Task<ResultadoOperacion<int?>> SeleccionarAsync(
            int idEstudiante,
            int idOfertaMateria,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "SeleccionarMateria",
                new
                {
                    p_IdEstudiante = idEstudiante,
                    p_IdOfertaMateria = idOfertaMateria
                },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        public async Task<ResultadoOperacion<int?>> EliminarSeleccionAsync(
            int idEstudiante,
            int idEstudianteMateria,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarAsync(
                "EliminarSeleccionMateria",
                new
                {
                    p_IdEstudiante = idEstudiante,
                    p_IdEstudianteMateria = idEstudianteMateria
                },
                cancellationToken);

            return ConvertirResultadoOperacion(respuesta);
        }

        public async Task<MateriasActualesEstudianteDto> ObtenerActualesEstudianteAsync(
            int idEstudiante,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarObjetoAsync(
                "ObtenerMateriasActualesEstudiante",
                new { p_IdEstudiante = idEstudiante },
                MapearMateriasActualesEstudiante,
                cancellationToken);

            return ObtenerDatos<MateriasActualesEstudianteDto>(respuesta)
                ?? new MateriasActualesEstudianteDto
                {
                    Resumen = CrearResumenVacio(idEstudiante),
                    Materias = []
                };
        }

        public async Task<ResultadoCompanierosClaseDto> ObtenerCompanierosAsync(
            int idEstudiante,
            int idOfertaMateria,
            CancellationToken cancellationToken)
        {
            RespuestaProcedimientoAlmacenado respuesta = await _servicioProcedimiento.EjecutarObjetoAsync(
                "ObtenerCompanierosPorClase",
                new
                {
                    p_IdEstudiante = idEstudiante,
                    p_IdOfertaMateria = idOfertaMateria
                },
                MapearCompanieros,
                cancellationToken);

            return ObtenerDatos<ResultadoCompanierosClaseDto>(respuesta)
                ?? new ResultadoCompanierosClaseDto
                {
                    EsExitoso = false,
                    Mensaje = respuesta.Mensaje ?? "No fue posible obtener los compañeros de clase.",
                    Companieros = []
                };
        }

        private static async Task<List<OfertaMateriaDto>> MapearOfertas(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            List<OfertaMateriaDto> ofertas = [];

            while (await lector.ReadAsync(cancellationToken))
            {
                ofertas.Add(new OfertaMateriaDto
                {
                    IdOfertaMateria = LeerEntero(lector, "IdOfertaMateria"),
                    IdMateria = LeerEntero(lector, "IdMateria"),
                    NombreMateria = LeerTexto(lector, "NombreMateria") ?? string.Empty,
                    Descripcion = LeerTexto(lector, "Descripcion"),
                    Creditos = LeerEntero(lector, "Creditos"),
                    IdProfesor = LeerEntero(lector, "IdProfesor"),
                    NombresProfesor = LeerTexto(lector, "NombresProfesor") ?? string.Empty,
                    ApellidosProfesor = LeerTexto(lector, "ApellidosProfesor") ?? string.Empty,
                    Grupo = LeerTexto(lector, "Grupo") ?? string.Empty,
                    CupoMaximo = LeerEnteroNulable(lector, "CupoMaximo"),
                    Activa = LeerBooleano(lector, "Activa")
                });
            }

            return ofertas;
        }

        private static async Task<MateriasActualesEstudianteDto?> MapearMateriasActualesEstudiante(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            ResumenMateriasActualesEstudianteDto? resumen = null;

            if (await lector.ReadAsync(cancellationToken))
            {
                resumen = new ResumenMateriasActualesEstudianteDto
                {
                    IdEstudiante = LeerEntero(lector, "IdEstudiante"),
                    MateriasSeleccionadas = LeerEntero(lector, "MateriasSeleccionadas"),
                    MaximoMaterias = LeerEntero(lector, "MaximoMaterias"),
                    MateriasDisponibles = LeerEntero(lector, "MateriasDisponibles"),
                    CreditosMaximos = LeerEntero(lector, "CreditosMaximos"),
                    CreditosSeleccionados = LeerEntero(lector, "CreditosSeleccionados")
                };
            }

            List<MateriaActualEstudianteDto> materias = [];

            if (await lector.NextResultAsync(cancellationToken))
            {
                while (await lector.ReadAsync(cancellationToken))
                {
                    materias.Add(new MateriaActualEstudianteDto
                    {
                        IdEstudianteMateria = LeerEntero(lector, "IdEstudianteMateria"),
                        IdOfertaMateria = LeerEntero(lector, "IdOfertaMateria"),
                        IdMateria = LeerEntero(lector, "IdMateria"),
                        NombreMateria = LeerTexto(lector, "NombreMateria") ?? string.Empty,
                        Creditos = LeerEntero(lector, "Creditos"),
                        Descripcion = LeerTexto(lector, "Descripcion"),
                        IdProfesor = LeerEntero(lector, "IdProfesor"),
                        NombreProfesor = LeerTexto(lector, "NombreProfesor") ?? string.Empty,
                        Grupo = LeerTexto(lector, "Grupo") ?? string.Empty,
                        CupoMaximo = LeerEnteroNulable(lector, "CupoMaximo"),
                        FechaSeleccion = LeerFecha(lector, "FechaSeleccion")
                    });
                }
            }

            if (resumen is null)
            {
                return null;
            }

            return new MateriasActualesEstudianteDto
            {
                Resumen = resumen,
                Materias = materias
            };
        }

        private static async Task<ResultadoCompanierosClaseDto?> MapearCompanieros(
            DbDataReader lector,
            CancellationToken cancellationToken)
        {
            if (!await lector.ReadAsync(cancellationToken))
            {
                return new ResultadoCompanierosClaseDto
                {
                    EsExitoso = true,
                    Mensaje = "No se encontraron compañeros para esta clase.",
                    Companieros = []
                };
            }

            if (TieneColumna(lector, "EsExitoso"))
            {
                return new ResultadoCompanierosClaseDto
                {
                    EsExitoso = LeerBooleano(lector, "EsExitoso"),
                    Mensaje = LeerTexto(lector, "Mensaje") ?? "No fue posible obtener los compañeros.",
                    Companieros = []
                };
            }

            List<CompanieroClaseDto> companieros = [];

            do
            {
                companieros.Add(new CompanieroClaseDto
                {
                    NombreMateria = LeerTexto(lector, "NombreMateria") ?? string.Empty,
                    Grupo = LeerTexto(lector, "Grupo") ?? string.Empty,
                    NombreProfesor = LeerTexto(lector, "NombreProfesor") ?? string.Empty,
                    NombreCompaniero = LeerTexto(lector, "NombreCompaniero") ?? string.Empty
                });
            }
            while (await lector.ReadAsync(cancellationToken));

            return new ResultadoCompanierosClaseDto
            {
                EsExitoso = true,
                Mensaje = "Consulta exitosa.",
                Companieros = companieros
            };
        }

        private static ResumenMateriasActualesEstudianteDto CrearResumenVacio(int idEstudiante)
        {
            return new ResumenMateriasActualesEstudianteDto
            {
                IdEstudiante = idEstudiante,
                MateriasSeleccionadas = 0,
                MaximoMaterias = 0,
                MateriasDisponibles = 0,
                CreditosMaximos = 0,
                CreditosSeleccionados = 0
            };
        }
    }
}
