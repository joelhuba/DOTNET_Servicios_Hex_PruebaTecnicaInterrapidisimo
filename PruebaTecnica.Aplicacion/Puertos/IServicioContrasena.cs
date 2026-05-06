namespace PruebaTecnica.Aplicacion.Puertos
{
    public interface IServicioContrasena
    {
        (byte[] Hash, byte[] Salt) CrearHash(string contrasena);

        bool Verificar(string contrasena, byte[] hashAlmacenado, byte[] saltAlmacenado);
    }
}
