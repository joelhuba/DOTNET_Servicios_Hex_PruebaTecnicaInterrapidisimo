namespace PruebaTecnica.Infraestructura.Excepciones
{
    public class ExcepcionInfraestructura : Exception
    {
        public ExcepcionInfraestructura(string? message) : base(message)
        {
        }

        public ExcepcionInfraestructura(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
