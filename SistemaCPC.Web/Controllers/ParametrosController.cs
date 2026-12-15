using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Models;
using SistemaCPC.Web.Seguridad;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

[Authorize(Roles = Roles.Directorio)]
public class ParametrosController : Controller
{
    private readonly ProxyApi _api;

    public ParametrosController(ProxyApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var parametros = await _api.Obtener<ParametrosDatos>("api/parametros");
        ViewData["Error"] = parametros.Error;
        return View(parametros.Datos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(decimal aporteMensual, decimal montoPorDefensa, int umbralInactividad,
        int topeDefensasMes)
    {
        var guardados = await _api.Enviar<ParametrosDatos>(HttpMethod.Put, "api/parametros",
            new { aporteMensual, montoPorDefensa, umbralInactividad, topeDefensasMes });

        if (guardados.Correcta)
        {
            TempData["Mensaje"] = "Parámetros guardados: rigen desde ahora en todos los cálculos y el cambio quedó en la bitácora.";
        }
        else
        {
            FormularioRechazado.Conservar(this, guardados);
        }

        return RedirectToAction(nameof(Index));
    }
}
