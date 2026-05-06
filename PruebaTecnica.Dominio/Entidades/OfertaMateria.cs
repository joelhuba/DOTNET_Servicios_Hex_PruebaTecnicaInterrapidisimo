namespace PruebaTecnica.Dominio.Entidades
{
    public sealed class OfertaMateria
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
}
