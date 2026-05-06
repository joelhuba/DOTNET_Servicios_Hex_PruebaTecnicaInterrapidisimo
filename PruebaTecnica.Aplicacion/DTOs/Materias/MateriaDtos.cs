namespace PruebaTecnica.Aplicacion.DTOs.Materias
{
    public sealed class SeleccionarMateriaSolicitud
    {
        public int IdOfertaMateria { get; init; }
    }

    public sealed class OfertaMateriaDto
    {
        public int IdOfertaMateria { get; init; }
        public int IdMateria { get; init; }
        public required string NombreMateria { get; init; }
        public string? Descripcion { get; init; }
        public int Creditos { get; init; }
        public int IdProfesor { get; init; }
        public required string NombresProfesor { get; init; }
        public required string ApellidosProfesor { get; init; }
        public required string Grupo { get; init; }
        public int? CupoMaximo { get; init; }
        public bool Activa { get; init; }
    }

    public sealed class CompanieroClaseDto
    {
        public required string NombreMateria { get; init; }
        public required string Grupo { get; init; }
        public required string NombreProfesor { get; init; }
        public required string NombreCompaniero { get; init; }
    }

    public sealed class ResumenMateriasActualesEstudianteDto
    {
        public int IdEstudiante { get; init; }
        public int MateriasSeleccionadas { get; init; }
        public int MaximoMaterias { get; init; }
        public int MateriasDisponibles { get; init; }
        public int CreditosMaximos { get; init; }
        public int CreditosSeleccionados { get; init; }
    }

    public sealed class MateriaActualEstudianteDto
    {
        public int IdEstudianteMateria { get; init; }
        public int IdOfertaMateria { get; init; }
        public int IdMateria { get; init; }
        public required string NombreMateria { get; init; }
        public int Creditos { get; init; }
        public string? Descripcion { get; init; }
        public int IdProfesor { get; init; }
        public required string NombreProfesor { get; init; }
        public required string Grupo { get; init; }
        public int? CupoMaximo { get; init; }
        public DateTime FechaSeleccion { get; init; }
    }

    public sealed class MateriasActualesEstudianteDto
    {
        public required ResumenMateriasActualesEstudianteDto Resumen { get; init; }
        public IReadOnlyList<MateriaActualEstudianteDto> Materias { get; init; } = [];
    }

    public sealed class ResultadoCompanierosClaseDto
    {
        public bool EsExitoso { get; init; }
        public required string Mensaje { get; init; }
        public IReadOnlyList<CompanieroClaseDto> Companieros { get; init; } = [];
    }
}
