using Reservas.Modelos;

namespace Reservas.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private static List<Usuario> _usuarios = new List<Usuario>();

        public UsuarioRepositorio()
        {            
            var usuarioAdmin = new Usuario()
            {
                Nombre = "admin",
                Contrasenia = "admin",
                NivelDeAcceso = NivelDeAcceso.admin
            };
            _usuarios.Add(usuarioAdmin);
            

        }

        public bool AutenticarUsuario(string nombreUsuario, string contraseña)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Contrasenia == contraseña);
            return usuario != null;
        }

        public Usuario ObtenerUsuario(string nombreUsuario, string contraseña)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Nombre == nombreUsuario && u.Contrasenia == contraseña);
            if (usuario != null) { throw  new InvalidOperationException("Usuario no encontrado"); }
            return usuario!;
        }
    }

}
