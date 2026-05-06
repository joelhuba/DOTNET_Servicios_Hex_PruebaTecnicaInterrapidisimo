using PruebaTecnica.Api.Excepciones;
using PruebaTecnica.Api.Extensiones;
using PruebaTecnica.Aplicacion.Envoltorios;
using PruebaTecnica.Aplicacion.Excepciones;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace PruebaTecnica.Api.Interceptores
{
    public class ManejadorErroresIntermediario(
        RequestDelegate siguiente,
        ILogger<ManejadorErroresIntermediario> logeador)
    {
        private readonly RequestDelegate _siguiente = siguiente;
        private readonly ILogger<ManejadorErroresIntermediario> _logeador = logeador;

        public async Task Invoke(HttpContext contexto)
        {
            try
            {
                await _siguiente(contexto);
            }
            catch (Exception error)
            {
                HttpResponse respuesta = contexto.Response;
                respuesta.ContentType = "application/json";

                Respuesta<string> modeloRespuesta = new()
                {
                    OperacionExitosa = false,
                    Mensaje = error.Message
                };

                switch (error)
                {
                    case ExcepcionApi:
                        respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;

                    case ValidacionExcepcion validacion:
                        respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                        modeloRespuesta.Errores = validacion.Errores;
                        break;

                    case KeyNotFoundException:
                        respuesta.StatusCode = (int)HttpStatusCode.NotFound;
                        break;

                    case ExcepcionNegocio:
                        respuesta.StatusCode = (int)HttpStatusCode.BadRequest;
                        modeloRespuesta.Mensaje = error.Message;
                        break;

                    default:
                        respuesta.StatusCode = (int)HttpStatusCode.InternalServerError;
                        modeloRespuesta.Mensaje = error.Message;
                        break;
                }

                Activity? activity = Activity.Current;
                activity?.SetStatus(ActivityStatusCode.Error, error.Message);
                activity?.AddEvent(new ActivityEvent("Handled exception", tags: new ActivityTagsCollection
                {
                    { "exception.type", error.GetType().ToString() },
                    { "exception.message", error.Message },
                    { "exception.stacktrace", error.StackTrace ?? string.Empty },
                    { "exception.source", "ErrorHandlerMiddleware" }
                }));

                _logeador.LogError(error, "Mediador de excepción: {Message}", error.Message);

                string resultado = JsonSerializer.Serialize(modeloRespuesta);
                await respuesta.WriteAsync(resultado);
            }
        }
    }
}
