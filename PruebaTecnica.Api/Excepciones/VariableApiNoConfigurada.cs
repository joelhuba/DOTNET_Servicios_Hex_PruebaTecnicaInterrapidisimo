using PruebaTecnica.Api.Constantes;

namespace PruebaTecnica.Api.Excepciones
{
    internal class VariableApiNoConfigurada(string nombreVariable)
          : ExcepcionApi(string.Format(MensajesError.VariableNoConfigurada, nombreVariable));
}
