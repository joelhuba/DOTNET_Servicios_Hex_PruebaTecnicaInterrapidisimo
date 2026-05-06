using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Api.Seguridad;
using PruebaTecnica.Aplicacion.Puertos;
using System.Text;

namespace PruebaTecnica.Api.Extensiones
{
    public static class JwtExtensiones
    {
        public static IServiceCollection AgregarSeguridadJwt(
            this IServiceCollection servicios,
            ApiConfiguracion configuracion)
        {
            byte[] clave = Encoding.UTF8.GetBytes(configuracion.JwtClaveSecreta);

            servicios
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opciones =>
                {
                    opciones.RequireHttpsMetadata = true;
                    opciones.SaveToken = false;
                    opciones.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = configuracion.JwtEmisor,
                        ValidateAudience = true,
                        ValidAudience = configuracion.JwtAudiencia,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(clave),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });

            servicios.AddAuthorization();
            servicios.AddScoped<IServicioTokenEstudiante, ServicioTokenEstudianteJwt>();

            return servicios;
        }

        public static IServiceCollection AgregarSwaggerConJwt(this IServiceCollection servicios)
        {
            servicios.AddSwaggerGen(opciones =>
            {
                opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Ingrese el token JWT sin el prefijo Bearer."
                });

                opciones.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            return servicios;
        }
    }
}
