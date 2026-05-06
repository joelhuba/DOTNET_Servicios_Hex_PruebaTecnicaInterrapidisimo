namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class Materia
    {
        public int IdMateria { get; init; }
        public required string NombreMateria { get; init; }
        public int Creditos { get; init; }
        public string? Descripcion { get; init; }
        public bool Activa { get; init; }
    }
}
