using Bibliotec_MVC_dev.Models;
using Bibliotec_MVC_DEV.Interfaces;
using Bibliotec_MVC_DEV.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Bibliotec_MVC_DEV.Controllers
{
    public class LoginController : Controller
    {

        private readonly IUsuariosService _usuariosService;

        public LoginController(IUsuariosService usuariosService)
        {
            _usuariosService = usuariosService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logar(string email, string senha)

        {
            Usuarios? usuario = await _usuariosService.AutenticarUsuario(email, senha);

            if (usuario != null)
            {
                HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());
                HttpContext.Session.SetString("Admin", usuario.TipoBib.ToString());

                return RedirectToAction("Indez", "Home");
            }

            ViewBag.Erro = "Usuário ou senha inválidos";
            return View("Index");

        }
    }
}