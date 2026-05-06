namespace PruebaTecnica.Infraestructura.Excepciones
{
    public sealed class ExcepcionVariableNoConfigurada(string nombreVariable)
        : ExcepcionInfraestructura($"La variable de entorno '{nombreVariable}' no está configurada.")
    {
    }
}
