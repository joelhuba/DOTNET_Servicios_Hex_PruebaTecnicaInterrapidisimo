using FluentValidation.Results;
using PruebaTecnica.Aplicacion.Constantes;

namespace PruebaTecnica.Aplicacion.Excepciones
{
    public class ValidacionExcepcion : Exception
    {
        public List<string> Errores { get; }

        public ValidacionExcepcion(IEnumerable<ValidationFailure> fallos) : base(Mensajes.ErrorGeneral)
        {
            Errores = [];
            foreach (ValidationFailure fallo in fallos)
            {
                Errores.Add(fallo.ErrorMessage);
            }
        }
    }
}
