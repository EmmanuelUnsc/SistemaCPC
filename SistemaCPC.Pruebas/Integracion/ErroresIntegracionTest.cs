using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SistemaCPC.Api.Dtos;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

[Trait("Categoria", "Integracion")]
public class ErroresIntegracionTest : IClassFixture<ApiPruebas>
{
    private readonly ApiPruebas entorno;

    public ErroresIntegracionTest(ApiPruebas entorno)
    {
        this.entorno = entorno;
    }

    private async Task<HttpClient> IniciarSesion(string registro, string contrasena)
    {
        var cliente = entorno.CrearCliente();
        using var ingreso = await cliente.PostAsJsonAsync("api/auth/login", new { registro, contrasena });
        var usuario = await ingreso.Content.ReadFromJsonAsync<LoginRespuesta>();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", usuario!.Token);
        return cliente;
    }

    [Fact]
    public async Task ElErrorDeUnaReglaIndicaSuCampo()
    {
        using var cliente = await IniciarSesion("dir01", "dir123");
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        using var repetido = await cliente.PostAsJsonAsync("api/afiliados", new
        {
            registro = "0457", nombre = "Registro repetido", fechaAfiliacion = hoy, fechaInicioCobro = hoy,
            contrasena = "1234"
        });
        var error = await repetido.Content.ReadFromJsonAsync<ErrorRespuesta>();

        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);
        Assert.Equal("Registro", error!.Campo);
    }

    [Fact]
    public async Task ElErrorSinCampoNoLoIncluye()
    {
        using var cliente = await IniciarSesion("dir01", "dir123");
        var error = await cliente.GetAsync("api/afiliados/no-existe");
        var cuerpo = await error.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.NotFound, error.StatusCode);
        Assert.False(cuerpo.TryGetProperty("campo", out _));
    }

    // El motivo se copia a la bitácora junto con el tipo y el registro: el más largo permitido tiene que caber.
    [Theory]
    [InlineData(200, HttpStatusCode.OK)]
    [InlineData(201, HttpStatusCode.BadRequest)]
    public async Task ElMotivoDelAjusteCabeEnLaBitacora(int largo, HttpStatusCode esperado)
    {
        using var cliente = await IniciarSesion("admin", "admin123");
        using var ajuste = await cliente.PostAsJsonAsync("api/ajustes", new
        {
            registro = "0457", tipo = new string('T', 40), monto = 1, motivo = new string('m', largo)
        });

        Assert.Equal(esperado, ajuste.StatusCode);
    }
}
