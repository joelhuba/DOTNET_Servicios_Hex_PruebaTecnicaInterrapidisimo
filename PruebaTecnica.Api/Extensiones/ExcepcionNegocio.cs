namespace PruebaTecnica.Api.Extensiones
{
    public class ExcepcionNegocio : Exception
    {
        public ExcepcionNegocio(string? message) : base(message)
        {
        }

        public ExcepcionNegocio(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
