using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace RepuestosTech.Web.Helpers;

//Se pone encima del controlador: [Rol("Administrador", "Almacen")]
//Sin sesion manda al login, con otro rol manda a su pagina de inicio
public class RolAttribute(params string[] roles) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        string? rol = context.HttpContext.Session.GetString("Rol");

        if (rol is null)
        {
            context.Result = new RedirectToActionResult("Login", "Cuenta", null);
            return;
        }

        if (!roles.Contains(rol))
        {
            if (context.Controller is Controller controller)
                controller.TempData["Error"] = "No tienes permiso para entrar a esa opcion.";

            context.Result = rol == "Cliente"
                ? new RedirectToActionResult("Index", "Catalogo", null)
                : new RedirectToActionResult("Index", "Home", null);
        }
    }
}
