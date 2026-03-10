using Microsoft.AspNetCore.Mvc;

namespace NetCoreSeguridadPersonalizada.Controllers
{
    public class UsuariosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Perfil()
        {
            return View();

        }
    }
}
