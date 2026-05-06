namespace PruebaTecnica.Aplicacion.DTOs.ProgramasCredito
{
    public sealed class AdherirProgramaCreditoSolicitud
    {
        public int IdProgramaCredito { get; init; }
    }

    public sealed class ProgramaCreditoDto
    {
        public int IdProgramaCredito { get; init; }
        public required string NombrePrograma { get; init; }
        public string? Descripcion { get; init; }
        public int CreditosMaximos { get; init; }
        public bool Activo { get; init; }
    }

    public sealed class ProgramaCreditoEstudianteDto
    {
        public int IdProgramaCredito { get; init; }
        public required string NombrePrograma { get; init; }
        public string? Descripcion { get; init; }
        public int CreditosMaximos { get; init; }
        public bool EsSeleccionado { get; init; }
        public int? IdEstudianteProgramaCredito { get; init; }
        public DateTime? FechaAdhesion { get; init; }
    }
}
