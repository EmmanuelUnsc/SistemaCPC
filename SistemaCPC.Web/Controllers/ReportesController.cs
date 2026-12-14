using SistemaCPC.Web.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Models;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

[Authorize(Roles = Roles.Directorio)]
public class ReportesController : Controller
{
    private const int PorPagina = 20;
    private const string FechasInvertidas = "La fecha «Desde» no puede ser posterior a «Hasta».";

    private readonly ProxyApi _api;

    public ReportesController(ProxyApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(DateOnly? desde, DateOnly? hasta)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var pantalla = new PantallaReporte { Desde = desde ?? new DateOnly(hoy.Year, 1, 1), Hasta = hasta ?? hoy };

        if (pantalla.Desde > pantalla.Hasta)
        {
            ViewData["Error"] = FechasInvertidas;
            return View(pantalla);
        }

        var reporte = await _api.Obtener<ReporteDatos>($"api/reportes/defensas{Periodo(pantalla.Desde, pantalla.Hasta)}");
        ViewData["Error"] = reporte.Error;
        pantalla.Reporte = reporte.Datos;
        return View(pantalla);
    }

    public async Task<IActionResult> Estados()
    {
        var reporte = await _api.Obtener<ReporteDatos>("api/reportes/estados");
        ViewData["Error"] = reporte.Error;
        return View(new PantallaReporte { Reporte = reporte.Datos });
    }

    public async Task<IActionResult> Matriz(int pagina = 1)
    {
        var reporte = await _api.Obtener<ReporteDatos>("api/reportes/matriz");
        ViewData["Error"] = reporte.Error;
        var filas = reporte.Datos?.Filas ?? new();

        var paginas = Math.Max(1, (int)Math.Ceiling(filas.Count / (double)PorPagina));
        pagina = Math.Clamp(pagina, 1, paginas);
        ViewData["Pagina"] = pagina;
        ViewData["Paginas"] = paginas;
        ViewData["Total"] = filas.Count;
        ViewData["Desde"] = filas.Count == 0 ? 0 : (pagina - 1) * PorPagina + 1;

        if (reporte.Datos != null)
        {
            reporte.Datos.Filas = filas.Skip((pagina - 1) * PorPagina).Take(PorPagina).ToList();
        }

        return View(new PantallaReporte { Reporte = reporte.Datos });
    }

    public async Task<IActionResult> Excel(string tipo, DateOnly? desde, DateOnly? hasta)
    {
        var volver = tipo switch
        {
            "defensas" => nameof(Index),
            "estados" => nameof(Estados),
            "matriz" => nameof(Matriz),
            _ => null
        };

        if (volver == null)
        {
            return NotFound();
        }

        if (tipo == "defensas" && desde > hasta)
        {
            return RedirectToAction(volver, new { desde, hasta });
        }

        var periodo = tipo == "defensas" ? Periodo(desde, hasta) : string.Empty;
        var archivo = await _api.ObtenerArchivo($"api/reportes/{tipo}/excel{periodo}");

        if (archivo == null)
        {
            TempData["Error"] = "No se pudo generar el Excel. Intente de nuevo.";
            return RedirectToAction(volver, tipo == "defensas" ? new { desde, hasta } : null);
        }

        var nombre = tipo == "defensas" ? $"Reporte defensas {desde:yyyy-MM-dd} a {hasta:yyyy-MM-dd}.xlsx" : $"Reporte {tipo}.xlsx";
        return File(archivo.Value.Datos, archivo.Value.Tipo, nombre);
    }

    private static string Periodo(DateOnly? desde, DateOnly? hasta) =>
        $"?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}";
}
