using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SistemaCPC.Web.Filtros;

public class FiltroCambioContrasena : IActionFilter
{
    public void OnActionExecuting(
        ActionExecutingContext contexto)
    {
        var usuario = contexto.HttpContext.User;

        if (usuario.Identity?.IsAuthenticated != true)
        {
            return;
        }

        if (!usuario.HasClaim(
            "DebeCambiarContrasena", "true"))
        {
            return;
        }

        var rutas = contexto.ActionDescriptor.RouteValues;

        rutas.TryGetValue("controller", out var controlador);
        rutas.TryGetValue("action", out var accion);

        if (string.Equals(
            controlador, "Cuenta",
            StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(
                accion, "Contrasena",
                StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                accion, "Logout",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }

        contexto.Result = new RedirectToActionResult(
            "Contrasena", "Cuenta", null);
    }

    public void OnActionExecuted(
        ActionExecutedContext contexto)
    {
    }
}
