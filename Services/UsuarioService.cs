
using Bibliotec_MVC_dev.Models;
using Bibliotec_MVC_DEV.Interfaces;

namespace Bibliotec_MVC_DEV.Services
{
    public class UsuarioService : IUsuariosService
    {
        private readonly IUsuarioRepository _usuariorepository;

        public UsuarioService(IUsuarioRepository usuariorepository)
        {
            _usuariorepository = usuariorepository;
        }

        public async Task<Usuarios?> AutenticarUsuario(string email, string senha)
        {
            return await _usuariorepository.BuscarPorEmailSenha(email, senha);
        }

    }
}