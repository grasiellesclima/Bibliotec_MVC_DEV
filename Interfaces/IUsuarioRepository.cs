
using Bibliotec_MVC_dev.Models;

namespace Bibliotec_MVC_DEV.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuarios?> BuscarPorEmailSenha(string email, string senha);
    }
}