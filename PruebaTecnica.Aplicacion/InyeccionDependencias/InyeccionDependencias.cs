using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica.Aplicacion.Comportamientos;
using System.Reflection;

namespace PruebaTecnica.Aplicacion.InyeccionDependencias
{
    public static class InyeccionDependencias
    {
        public static void AgregarCapaAplicacion(this IServiceCollection servicios)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            servicios.AddMediatR(configuracion =>
            {
                configuracion.RegisterServicesFromAssemblies(assembly);
                configuracion.AddOpenBehavior(typeof(ValidacionComportamiento<,>));
            });

            servicios.AddValidatorsFromAssembly(assembly);
        }
    }
}
