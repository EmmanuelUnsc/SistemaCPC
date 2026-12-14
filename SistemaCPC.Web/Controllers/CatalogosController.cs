using SistemaCPC.Web.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Models;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

[Authorize(Roles = Roles.Directorio)]
public class CatalogosController : Controller
{
    private static readonly Dictionary<string, string> Nombres = new()
    {
        ["universidades"] = "Universidad",
        ["carreras"] = "Carrera",
        ["modalidades"] = "Modalidad"
    };

    private readonly ProxyApi _api;

    public CatalogosController(ProxyApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(string tipo = "universidades")
    {
        if (!Nombres.ContainsKey(tipo))
        {
            return NotFound();
        }

        var pantalla = new PantallaCatalogos { Tipo = tipo };

        if (tipo == "universidades")
        {
            var universidades = await _api.Obtener<List<UniversidadDatos>>("api/catalogos/universidades");
            ViewData["Error"] = universidades.Error;
            pantalla.Universidades = universidades.Datos ?? new();
        }
        else
        {
            var elementos = await _api.Obtener<List<CatalogoDatos>>($"api/catalogos/{tipo}");
            ViewData["Error"] = elementos.Error;
            pantalla.Elementos = elementos.Datos ?? new();
        }

        return View(pantalla);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(string tipo, int? id, string? nombre, string? direccion, string? autoridad, string? cargo)
    {
        if (!Nombres.TryGetValue(tipo, out var cual))
        {
            return NotFound();
        }

        object datos = tipo == "universidades"
            ? new { nombre = nombre ?? string.Empty, direccion, autoridad, cargo }
            : new { nombre = nombre ?? string.Empty };

        var guardado = id is > 0
            ? await _api.Enviar<CatalogoDatos>(HttpMethod.Put, $"api/catalogos/{tipo}/{id}", datos)
            : await _api.Enviar<CatalogoDatos>(HttpMethod.Post, $"api/catalogos/{tipo}", datos);

        if (guardado.Correcta)
        {
            TempData["Mensaje"] = id is > 0
                ? $"{cual} «{guardado.Datos!.Nombre}» actualizada en el catálogo."
                : $"{cual} «{guardado.Datos!.Nombre}» agregada: ya se puede elegir al registrar una defensa.";
        }
        else
        {
            FormularioRechazado.Conservar(this, guardado, clave: "id", valor: id?.ToString());
        }

        return RedirectToAction(nameof(Index), new { tipo });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Quitar(string tipo, int? id)
    {
        if (!Nombres.TryGetValue(tipo, out var cual))
        {
            return NotFound();
        }

        if (id is not > 0)
        {
            TempData["Error"] = "Elija en la lista lo que quiere quitar del catálogo.";
            return RedirectToAction(nameof(Index), new { tipo });
        }

        var quitado = await _api.Eliminar($"api/catalogos/{tipo}/{id}");

        if (quitado.Correcta)
        {
            TempData["Mensaje"] = $"{cual} quitada del catálogo.";
        }
        else
        {
            TempData["Error"] = quitado.Error;
        }

        return RedirectToAction(nameof(Index), new { tipo });
    }
}
