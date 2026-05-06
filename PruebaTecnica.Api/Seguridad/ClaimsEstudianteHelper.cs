using System.Security.Claims;

namespace PruebaTecnica.Api.Seguridad
{
    public static class ClaimsEstudianteHelper
    {
        public static int? ObtenerIdEstudiante(HttpContext contexto)
        {
            string? id = contexto.User.FindFirstValue("idEstudiante")
                ?? contexto.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? contexto.User.FindFirstValue("sub");

            return int.TryParse(id, out int idEstudiante) ? idEstudiante : null;
        }
    }
}
