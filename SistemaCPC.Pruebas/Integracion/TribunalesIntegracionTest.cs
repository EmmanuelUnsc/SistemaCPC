using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SistemaCPC.Api.Dtos;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

[Trait("Categoria", "Integracion")]
public class TribunalesIntegracionTest : IClassFixture<ApiPruebas>
{
    private readonly ApiPruebas entorno;

    public TribunalesIntegracionTest(ApiPruebas entorno)
    {
        this.entorno = entorno;
    }

    [Fact]
    public async Task SoloDevuelveTribunalesHabilitadosYSinBaja()
    {
        using var cliente = entorno.CrearCliente();

        using var ingreso = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new { registro = "dir01", contrasena = "dir123" });

        var usuario = await ingreso.Content.ReadFromJsonAsync<LoginRespuesta>();

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", usuario!.Token);

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        using var alta = await cliente.PostAsJsonAsync(
            "api/afiliados",
            new
            {
                registro = "T-BAJA",
                nombre = "Tribunal con baja",
                fechaAfiliacion = hoy,
                fechaInicioCobro = hoy,
                esTribunal = true,
                contrasena = "1234"
            });

        Assert.Equal(HttpStatusCode.Created, alta.StatusCode);

        using var baja = await cliente.PostAsJsonAsync(
            "api/afiliados/T-BAJA/baja",
            new { motivo = "Renuncia", fecha = hoy });

        Assert.Equal(HttpStatusCode.OK, baja.StatusCode);

        var tribunales = await cliente.GetFromJsonAsync<List<AfiliadoRespuesta>>(
            "api/afiliados/tribunales");

        Assert.NotNull(tribunales);
        Assert.Contains(tribunales, t => t.Registro == "0457");
        Assert.DoesNotContain(tribunales, t => t.Registro == "0458");
        Assert.DoesNotContain(tribunales, t => t.Registro == "T-BAJA");
    }
}
