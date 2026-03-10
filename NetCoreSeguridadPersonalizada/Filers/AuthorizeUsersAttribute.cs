using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NetCoreSeguridadPersonalizada.Filers
{
    public class AuthorizeUsersAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        //este metodo es el que perimitiria impedir el acceso a los usuarios que no esten autorizados,
        //se puede agregar la logica para validar el token o las credenciales del usuario
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            //el usuario que se ha validado en nuestra app 
            //esta dentro de Context y en una propiedad llamada User,
            //esta propiedad tiene una propiedad llamada Identity y esta a
            //su vez tiene una propiedad llamada IsAuthenticated
            //1) Identity; nombre del usuario y si es activo o no 
            //2)Principal: EL role del usuario
            var user = context.HttpContext.User;
            //el filtro solamente preguntara si existe el user
            //solo entra en accion si no existe 
            if (!user.Identity.IsAuthenticated)
            {
                //si el usuario no esta autenticado, lo llevabmos a login 
                //a la ruta debemos llevarle un controller y una accion, en este caso
                //el controller es Managed y la accion es Login
                RouteValueDictionary rutaLogin = new RouteValueDictionary(
                    new
                    {
                        controller = "Managed",
                        action = "Login"
                    });
                //devolvemos la peticion a login 
                context.Result = new RedirectToRouteResult(rutaLogin);





            }
        }
    }
}
