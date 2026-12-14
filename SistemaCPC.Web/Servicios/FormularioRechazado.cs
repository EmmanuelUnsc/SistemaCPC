using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SistemaCPC.Web.Servicios;

// Lo que el usuario escribió en un formulario que la API rechazó y el error de cada campo.
// Viaja en TempData hasta la pantalla, donde site.js lo vuelve a poner en el formulario (cpcRestaurar).
public record FormularioRechazado(string Accion, string? Pestana, string? Clave, string? Valor,
    Dictionary<string, string> Campos, Dictionary<string, string> Errores)
{
    private const string Excluido = "contrasena";

    /// <param name="pestana">Pestaña que se abre al volver (data-pestana).</param>
    /// <param name="clave">Dato de la fila que se estaba editando (data-clave), para volver a elegirla.</param>
    /// <param name="nombres">Campos que en el formulario se llaman distinto que en la API.</param>
    public static void Conservar<T>(Controller controlador, RespuestaApi<T> respuesta, string? pestana = null,
        string? clave = null, string? valor = null, Dictionary<string, string>? nombres = null)
    {
        var formulario = controlador.Request.Form;
        var errores = new Dictionary<string, string>();

        foreach (var (campo, mensaje) in respuesta.ErroresPorCampo ?? new())
        {
            var nombre = nombres?.GetValueOrDefault(campo) ?? campo;
            var enviado = formulario.Keys.FirstOrDefault(k => k.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (enviado != null)
            {
                errores[enviado] = mensaje;
            }
        }

        // La contraseña no se guarda ni se devuelve: hay que escribirla otra vez.
        var campos = formulario
            .Where(c => !c.Key.StartsWith("__") && c.Key != Excluido)
            .ToDictionary(c => c.Key, c => c.Value.ToString());

        var aviso = errores.Count > 0 && errores.Count == respuesta.ErroresPorCampo!.Count
            ? "No se guardó: revise los campos marcados en rojo."
            : respuesta.Error;

        if (!string.IsNullOrEmpty(formulario[Excluido]))
        {
            aviso += " Vuelva a escribir la contraseña.";
        }

        if (formulario.Files.Any(f => f.Length > 0))
        {
            aviso += " Vuelva a elegir la foto.";
        }

        controlador.TempData["Error"] = aviso;
        controlador.TempData["FormularioRechazado"] = JsonSerializer.Serialize(
            new FormularioRechazado(controlador.Request.Path, pestana, clave, valor, campos, errores),
            JsonSerializerOptions.Web);
    }
}
