namespace PruebaTecnica.Infraestructura.Envoltorios
{
    public sealed class RespuestaProcedimientoAlmacenado
    {
        public bool EsExitoso { get; set; }
        public string? Mensaje { get; set; }
        public object? Datos { get; set; }
    }
}
