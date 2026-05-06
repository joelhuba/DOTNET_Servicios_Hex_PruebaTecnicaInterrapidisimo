namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class ProgramaCredito
    {
        public int IdProgramaCredito { get; init; }
        public required string NombrePrograma { get; init; }
        public string? Descripcion { get; init; }
        public int CreditosMaximos { get; init; }
        public bool Activo { get; init; }
    }
}
