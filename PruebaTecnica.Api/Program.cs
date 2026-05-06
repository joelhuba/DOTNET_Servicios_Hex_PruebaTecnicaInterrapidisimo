using DotNetEnv;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Extensiones;
using PruebaTecnica.Aplicacion.InyeccionDependencias;
using PruebaTecnica.Infraestructura.InyeccionDependencias;

Env.Load();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

ApiConfiguracion configuracion = builder.Services.InstanciarConfiguracionApi();

if (configuracion.TelemetriaConfigurada)
{
    builder.Services.ConfigureDynatraceTrazas(configuracion);
    builder.Logging.ConfigurarDynatraceLogs(configuracion);
}

builder.Services.AddCustomCors(configuracion);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AgregarSwaggerConJwt();
builder.Services.AgregarSeguridadJwt(configuracion);
builder.Services.AgregarCapaAplicacion();
builder.Services.AgregarCapaInfraestructura();

WebApplication app = builder.Build();

app.ConfigurePipeline();

app.Run();
