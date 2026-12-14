using System.Net;
using System.Text.Json;
using SistemaCPC.Web.Models;

namespace SistemaCPC.Web.Servicios;

public record ResultadoLogin(LoginRespuesta? Usuario, string? Error);

public interface IServicioAutenticacion
{
    Task<ResultadoLogin> IniciarSesion(string registro, string contrasena);
}

// Patrón Proxy
public class ProxyAutenticacion : IServicioAutenticacion
{
    private readonly IHttpClientFactory _clientes;

    public ProxyAutenticacion(IHttpClientFactory clientes)
    {
        _clientes = clientes;
    }

    public async Task<ResultadoLogin> IniciarSesion(
        string registro, string contrasena)
    {
        var api = _clientes.CreateClient("Api");

        HttpResponseMessage respuesta;

        try
        {
            respuesta = await api.PostAsJsonAsync(
                "api/auth/login",
                new { registro, contrasena });
        }
        catch (HttpRequestException)
        {
            return new ResultadoLogin(null,
                "No se pudo conectar con la API. Verifique que SistemaCPC.Api esté en ejecución.");
        }

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            return new ResultadoLogin(null,
                "Registro o contraseña incorrectos.");
        }

        if (respuesta.StatusCode == HttpStatusCode.TooManyRequests)
        {
            var mensaje = "Demasiados intentos. Espere un minuto y vuelva a intentar.";

            try
            {
                var cuerpo = await respuesta.Content
                    .ReadFromJsonAsync<JsonElement>();

                if (cuerpo.ValueKind == JsonValueKind.Object &&
                    cuerpo.TryGetProperty("mensaje", out var error) &&
                    error.ValueKind == JsonValueKind.String)
                {
                    mensaje = error.GetString() ?? mensaje;
                }
            }
            catch (JsonException)
            {
                // Se conserva el mensaje predeterminado.
            }

            return new ResultadoLogin(null, mensaje);
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            return new ResultadoLogin(null,
                "Ingrese su registro y su contraseña.");
        }

        return new ResultadoLogin(
            await respuesta.Content.ReadFromJsonAsync<LoginRespuesta>(),
            null);
    }
}