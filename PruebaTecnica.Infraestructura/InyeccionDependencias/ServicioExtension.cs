using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using PruebaTecnica.Aplicacion.Puertos;
using PruebaTecnica.Infraestructura.Adaptadores;
using PruebaTecnica.Infraestructura.Configuracion;
using PruebaTecnica.Infraestructura.Envoltorios;
using PruebaTecnica.Infraestructura.Excepciones;
using PruebaTecnica.Infraestructura.Interfaces;
using PruebaTecnica.Infraestructura.Seguridad;
using PruebaTecnica.Infraestructura.Services;

namespace PruebaTecnica.Infraestructura.InyeccionDependencias
{
    public static class ServicioExtension
    {
        private const string NombreVariableConexion = "CONEXION_APLICACION_ACADEMICA";
        private const string NombreVariableConexionCompatibilidad = "CONEXION_PAGO_EN_CASA";

        public static void AgregarCapaInfraestructura(this IServiceCollection servicios)
        {
            ConfiguracionInfraestructura configuracion = new(
                CadenaConexionBaseDatos: ObtenerCadenaConexionBaseDatos());

            servicios.AddSingleton(configuracion);
            servicios.AddScoped(_ => new MySqlConnection(configuracion.CadenaConexionBaseDatos));
            servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
            servicios.AddScoped<IServicioContrasena, ServicioContrasenaArgon2>();
            servicios.AddScoped<IServicioComandoBaseDatos, ServicioComandoBaseDatos>();
            servicios.AddScoped<IServicioEjecutarProcedimientoAlmacenado, ServicioEjecutarProcedimientoAlmacenado>();
            servicios.AddScoped<IEstudianteRepositorio, RepositorioEstudiante>();
            servicios.AddScoped<IMateriaRepositorio, RepositorioMateria>();
            servicios.AddScoped<IProgramaCreditoRepositorio, RepositorioProgramaCredito>();
        }

        private static string ObtenerCadenaConexionBaseDatos()
        {
            string? valor = Environment.GetEnvironmentVariable(NombreVariableConexion);

            if (string.IsNullOrWhiteSpace(valor))
            {
                valor = Environment.GetEnvironmentVariable(NombreVariableConexionCompatibilidad);
            }

            return !string.IsNullOrWhiteSpace(valor)
                ? valor
                : throw new ExcepcionVariableNoConfigurada(NombreVariableConexion);
        }
    }
}
