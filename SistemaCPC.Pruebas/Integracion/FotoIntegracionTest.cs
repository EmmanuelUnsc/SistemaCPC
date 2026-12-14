using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using SistemaCPC.Api.Dtos;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

[Trait("Categoria", "Integracion")]
public class FotoIntegracionTest : IClassFixture<ApiPruebas>
{
    private readonly ApiPruebas entorno;

    public FotoIntegracionTest(ApiPruebas entorno)
    {
        this.entorno = entorno;
    }

    private static async Task<HttpStatusCode> Subir(
        HttpClient cliente,
        byte[] datos,
        string nombre,
        string tipo)
    {
        using var contenido = new ByteArrayContent(datos);
        contenido.Headers.ContentType = new MediaTypeHeaderValue(tipo);

        using var formulario = new MultipartFormDataContent();
        formulario.Add(contenido, "foto", nombre);

        using var respuesta = await cliente.PutAsync(
            "api/afiliados/0457/foto", formulario);

        return respuesta.StatusCode;
    }

    [Fact]
    public async Task SoloSeAceptanImagenesReales()
    {
        using var cliente = entorno.CrearCliente();

        using var ingreso = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new { registro = "dir01", contrasena = "dir123" });

        var usuario = await ingreso.Content.ReadFromJsonAsync<LoginRespuesta>();

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", usuario!.Token);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            await Subir(cliente, Encoding.UTF8.GetBytes("esto es un texto"), "foto.jpg", "image/jpeg"));

        // PNG de 1 x 1 píxel.
        var png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");

        Assert.Equal(
            HttpStatusCode.NoContent,
            await Subir(cliente, png, "foto.png", "image/png"));
    }
}
