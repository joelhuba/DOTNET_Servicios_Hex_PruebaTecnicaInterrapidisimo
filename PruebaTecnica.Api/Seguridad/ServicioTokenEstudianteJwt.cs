using Microsoft.IdentityModel.Tokens;
using PruebaTecnica.Api.Configuraciones;
using PruebaTecnica.Aplicacion.DTOs.Estudiantes;
using PruebaTecnica.Aplicacion.Puertos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PruebaTecnica.Api.Seguridad
{
    public sealed class ServicioTokenEstudianteJwt(ApiConfiguracion configuracion) : IServicioTokenEstudiante
    {
        public TokenEstudianteGeneradoDto GenerarToken(EstudianteAutenticadoDto estudiante)
        {
            DateTime expiraEn = DateTime.UtcNow.AddMinutes(configuracion.JwtExpiracionMinutos);
            byte[] clave = Encoding.UTF8.GetBytes(configuracion.JwtClaveSecreta);

            Claim[] claims =
            [
                new(JwtRegisteredClaimNames.Sub, estudiante.IdEstudiante.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.Email, estudiante.Correo),
                new(JwtRegisteredClaimNames.Name, $"{estudiante.Nombres} {estudiante.Apellidos}"),
                new("idEstudiante", estudiante.IdEstudiante.ToString()),
                new("nombres", estudiante.Nombres),
                new("apellidos", estudiante.Apellidos),
                new("correo", estudiante.Correo)
            ];

            JwtSecurityToken token = new(
                issuer: configuracion.JwtEmisor,
                audience: configuracion.JwtAudiencia,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiraEn,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(clave),
                    SecurityAlgorithms.HmacSha256));

            return new TokenEstudianteGeneradoDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiraEn = expiraEn
            };
        }
    }
}
