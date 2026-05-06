using PruebaTecnica.Aplicacion.DTOs.Estudiantes;

namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IServicioTokenEstudiante
    {
        TokenEstudianteGeneradoDto GenerarToken(EstudianteAutenticadoDto estudiante);
    }
}
