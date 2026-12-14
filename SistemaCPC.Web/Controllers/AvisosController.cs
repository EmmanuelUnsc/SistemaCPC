using SistemaCPC.Web.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Models;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

[Authorize(Roles = Roles.Directorio)]
public class AvisosController : Controller
{
    private readonly ProxyApi _api;

    public AvisosController(ProxyApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var avisos = await _api.Obtener<List<AvisoDatos>>("api/avisos");
        ViewData["Error"] = avisos.Error;
        return View(avisos.Datos ?? new());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(int? id, string? titulo, string? mensaje, DateOnly? fechaVencimiento)
    {
        var datos = new { titulo = titulo ?? string.Empty, mensaje = mensaje ?? string.Empty, fechaVencimiento };

        var guardado = id is > 0
            ? await _api.Enviar<AvisoDatos>(HttpMethod.Put, $"api/avisos/{id}", datos)
            : await _api.Enviar<AvisoDatos>(HttpMethod.Post, "api/avisos", datos);

        if (guardado.Correcta)
        {
            TempData["Mensaje"] = id is > 0
                ? $"Aviso «{guardado.Datos!.Titulo}» actualizado."
                : $"Aviso «{guardado.Datos!.Titulo}» publicado; los afiliados lo ven hasta el {Formato.Fecha(guardado.Datos.FechaVencimiento)}.";
        }
        else
        {
            FormularioRechazado.Conservar(this, guardado, clave: "id", valor: id?.ToString());
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retirar(int? id)
    {
        if (id is not > 0)
        {
            TempData["Error"] = "Elija en la lista el aviso que quiere retirar.";
            return RedirectToAction(nameof(Index));
        }

        var retirado = await _api.Eliminar($"api/avisos/{id}");

        if (retirado.Correcta)
        {
            TempData["Mensaje"] = "Aviso retirado: los afiliados ya no lo ven.";
        }
        else
        {
            TempData["Error"] = retirado.Error;
        }

        return RedirectToAction(nameof(Index));
    }
}
