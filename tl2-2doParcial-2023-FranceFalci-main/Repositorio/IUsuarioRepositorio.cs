using Reservas.Modelos;

namespace Reservas.Repositorio
{
    public interface IUsuarioRepositorio
    {
        bool AutenticarUsuario(string nombreUsuario, string contraseña);
        Usuario ObtenerUsuario(string nombreUsuario, string contraseña);
    }
}