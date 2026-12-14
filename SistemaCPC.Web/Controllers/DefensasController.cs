using SistemaCPC.Web.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaCPC.Web.Models;
using SistemaCPC.Web.Servicios;

namespace SistemaCPC.Web.Controllers;

[Authorize(Roles = Roles.Directorio)]
public class DefensasController : Controller
{
    private readonly ProxyApi _api;

    public DefensasController(ProxyApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index()
    {
        var defensas = await _api.Obtener<List<DefensaDatos>>("api/defensas");
        var afiliados = await _api.Obtener<List<AfiliadoDatos>>("api/afiliados");
        var universidades = await _api.Obtener<List<UniversidadDatos>>("api/catalogos/universidades");
        var carreras = await _api.Obtener<List<CatalogoDatos>>("api/catalogos/carreras");
        var modalidades = await _api.Obtener<List<CatalogoDatos>>("api/catalogos/modalidades");
        var parametros = await _api.Obtener<ParametrosDatos>("api/parametros");
        ViewData["Error"] = defensas.Error ?? afiliados.Error ?? universidades.Error ?? carreras.Error ?? modalidades.Error
                            ?? parametros.Error;

        return View(new PantallaDefensas
        {
            Defensas = defensas.Datos ?? new(),
            Tribunales = (afiliados.Datos ?? new()).Where(a => a.EsTribunal && a.FechaBaja == null).ToList(),
            Universidades = universidades.Datos ?? new(),
            Carreras = carreras.Datos ?? new(),
            Modalidades = modalidades.Datos ?? new(),
            TopeDefensasMes = parametros.Datos?.TopeDefensasMes ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(FormularioDefensa formulario)
    {
        var id = formulario.Id;

        if (formulario.Fecha == null)
        {
            TempData["Error"] = "La fecha de la defensa es obligatoria.";
            return RedirectToAction(nameof(Index));
        }

        if (formulario.UniversidadId == null)
        {
            TempData["Error"] = "Elija la universidad de la defensa.";
            return RedirectToAction(nameof(Index));
        }

        var datos = new
        {
            numeroOficio = (formulario.NumeroOficio ?? string.Empty).Trim(),
            formulario.UniversidadId,
            carta = (formulario.Carta ?? string.Empty).Trim(),
            formulario.Fecha,
            registroTribunal = formulario.RegistroTribunal ?? string.Empty,
            formulario.OficioUniversidad,
            formulario.FechaRecepcion,
            formulario.Estudiante,
            formulario.CarreraId,
            formulario.ModalidadId,
            formulario.Hora,
            formulario.Direccion,
            formulario.Aula
        };

        var guardada = id is > 0
            ? await _api.Enviar<DefensaGuardada>(HttpMethod.Put, $"api/defensas/{id}", datos)
            : await _api.Enviar<DefensaGuardada>(HttpMethod.Post, "api/defensas", datos);

        if (!guardada.Correcta)
        {
            TempData["Error"] = guardada.Error;
            return RedirectToAction(nameof(Index));
        }

        TempData["Mensaje"] = id is > 0
            ? $"Defensa {guardada.Datos!.NumeroOficio} corregida."
            : $"Defensa {guardada.Datos!.NumeroOficio} registrada para {guardada.Datos.Tribunal}; queda por pagar.";

        if (guardada.Datos.Advertencias.Count > 0)
        {
            TempData["Advertencia"] = string.Join(" ", guardada.Datos.Advertencias);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Pago()
    {
        var defensas = await _api.Obtener<List<DefensaDatos>>("api/defensas");
        var parametros = await _api.Obtener<ParametrosDatos>("api/parametros");
        ViewData["Error"] = defensas.Error ?? parametros.Error;
        var todas = defensas.Datos ?? new();

        return View(new PantallaPagoDefensa
        {
            PorPagar = todas.Where(d => d.Estado == "PorPagar").OrderBy(d => d.Fecha).ToList(),
            Pagadas = todas.Where(d => d.Estado == "Pagada").ToList(),
            MontoPorDefensa = parametros.Datos?.MontoPorDefensa ?? 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pagar(int? id, string? numeroRecibo, DateOnly? fecha, decimal? monto)
    {
        if (id is not > 0)
        {
            TempData["Error"] = "Elija en la lista la defensa que quiere pagar.";
            return RedirectToAction(nameof(Pago));
        }

        var recibo = await _api.Enviar<ReciboDefensaRegistrado>(HttpMethod.Post, $"api/defensas/{id}/pago",
            new { numeroRecibo = numeroRecibo ?? string.Empty, fecha, monto });

        if (recibo.Correcta)
        {
            TempData["Mensaje"] = $"Defensa {recibo.Datos!.NumeroOficio} pagada con el recibo {recibo.Datos.NumeroRecibo} " +
                                  $"por {Formato.Bs(recibo.Datos.Monto)}. Saldo de defensas de {recibo.Datos.Tribunal}: " +
                                  $"{Formato.Bs(recibo.Datos.SaldoAnterior)} a {Formato.Bs(recibo.Datos.SaldoNuevo)}.";
        }
        else
        {
            TempData["Error"] = recibo.Error;
        }

        return RedirectToAction(nameof(Pago));
    }
}
