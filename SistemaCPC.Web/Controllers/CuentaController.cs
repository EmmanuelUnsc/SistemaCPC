using SistemaCPC.Web.Seguridad;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

public class CuentaController : Controller
{
    private readonly IServicioAutenticacion _autenticacion;

    private readonly ProxyApi _api;

    public CuentaController(IServicioAutenticacion autenticacion, ProxyApi api)
    {
        _autenticacion = autenticacion;
        _api = api;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
    string registro, string contrasena)
    {
        ViewData["Registro"] = registro;

        var resultado = await _autenticacion.IniciarSesion(
            registro, contrasena);

        if (resultado.Usuario == null)
        {
            ViewData["Error"] = resultado.Error;
            return View();
        }

        var usuario = resultado.Usuario;
        var roles = RolesDelToken.Leer(usuario.Token);

        if (roles.Count == 0)
        {
            ViewData["Error"] =
                "No se pudieron obtener los permisos del usuario.";
            return View();
        }

        var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
        new(ClaimTypes.Name, usuario.Registro),
        new("Nombre", usuario.Nombre)
    };

        claims.AddRange(roles);

        if (usuario.EsTribunal)
        {
            claims.Add(new Claim("EsTribunal", "true"));
        }

        claims.AddRange(ProxyApi.ClaimsDelToken(usuario));

        var identidad = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad));
        if (usuario.DebeCambiarContrasena)
        {
            return RedirectToAction(nameof(Contrasena));
        }
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    [Authorize]
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contrasena(
    string contrasenaActual,
    string contrasenaNueva,
    string confirmacion)
    {
        var cambio = await _api.Enviar<object>(
            HttpMethod.Put,
            "api/auth/contrasena",
            new
            {
                contrasenaActual,
                contrasenaNueva,
                confirmacion
            });

        if (!cambio.Correcta)
        {
            ViewData["Error"] = cambio.Error;
            return View();
        }

        var claims = HttpContext.User.Claims
            .Where(c => c.Type != "DebeCambiarContrasena")
            .ToList();

        var identidad = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identidad);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        HttpContext.User = principal;

        TempData["Mensaje"] =
            "Su contraseña se cambió. La próxima vez ingrese con la contraseña nueva.";

        return RedirectToAction("Index", "Home");
    }
    public async Task<IActionResult> contrasena(string contrasenaActual, string contrasenaNueva, string confirmacion)
    {
        var cambio = await _api.Enviar<object>(HttpMethod.Put, "api/auth/contrasena",
            new { contrasenaActual, contrasenaNueva, confirmacion });

        if (!cambio.Correcta)
        {
            ViewData["Error"] = cambio.Error;
            return View();
        }

        TempData["Mensaje"] = "Su contraseña se cambió. La próxima vez ingrese con la contraseña nueva.";
        return RedirectToAction(nameof(Contrasena));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
