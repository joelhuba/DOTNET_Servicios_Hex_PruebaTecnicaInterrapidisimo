using Konscious.Security.Cryptography;
using PruebaTecnica.Aplicacion.Puertos;
using System.Security.Cryptography;
using System.Text;

namespace PruebaTecnica.Infraestructura.Seguridad
{
    public sealed class ServicioContrasenaArgon2 : IServicioContrasena
    {
        private const int TamanoHash = 64;
        private const int TamanoSalt = 32;
        private const int GradoParalelismo = 8;
        private const int TamanoMemoriaKb = 65536;
        private const int Iteraciones = 4;

        public (byte[] Hash, byte[] Salt) CrearHash(string contrasena)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(TamanoSalt);
            byte[] hash = CalcularHash(contrasena, salt);
            return (hash, salt);
        }

        public bool Verificar(string contrasena, byte[] hashAlmacenado, byte[] saltAlmacenado)
        {
            byte[] hashCalculado = CalcularHash(contrasena, saltAlmacenado);
            return CryptographicOperations.FixedTimeEquals(hashCalculado, hashAlmacenado);
        }

        private static byte[] CalcularHash(string contrasena, byte[] salt)
        {
            using Argon2id hasher = new(Encoding.UTF8.GetBytes(contrasena))
            {
                Salt = salt,
                DegreeOfParallelism = GradoParalelismo,
                MemorySize = TamanoMemoriaKb,
                Iterations = Iteraciones
            };

            return hasher.GetBytes(TamanoHash);
        }
    }
}
