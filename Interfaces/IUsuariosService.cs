
using Bibliotec_MVC_dev.Models;

namespace Bibliotec_MVC_DEV.Interfaces
{
    public interface IUsuariosService
    {
        Task<Usuarios?> AutenticarUsuario (string email, string senha);
    }
}