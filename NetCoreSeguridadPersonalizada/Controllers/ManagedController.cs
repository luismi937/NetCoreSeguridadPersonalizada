using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace NetCoreSeguridadPersonalizada.Controllers
{
    public class ManagedController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (username.ToLower() == "admin" && password == "1234")
            {
                //por medidas de seguridad se genera una cookie
                //cifrada que es para saber si el user se ha validado 
                //en este explorador o no
                ClaimsIdentity identidad = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme,
                    ClaimTypes.Name, ClaimTypes.Role);
                //un claim es informacion del usuario
                Claim claimUsername = new Claim(ClaimTypes.Name, username);
                Claim claimRole = new Claim(ClaimTypes.Role, "USUARIO");
                //creamos un usuario principal con esta identidad
                ClaimsPrincipal principal = new ClaimsPrincipal(identidad);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    principal, new AuthenticationProperties { ExpiresUtc = DateTime.Now.AddMinutes(10) });
                return RedirectToAction("Perfil", "Usuarios");

            }
            else
            {
                ViewData["Mensaje"] = "Usuario o contraseña incorrectos";
                return View();
            }

        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
