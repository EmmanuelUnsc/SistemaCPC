using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

public sealed class ApiPruebasConLimite : ApiPruebas
{
    public ApiPruebasConLimite() : base(5)
    {
    }
}

[Trait("Categoria", "Integracion")]
public class IntentosIntegracionTest : IClassFixture<ApiPruebasConLimite>
{
    private readonly ApiPruebasConLimite entorno;

    public IntentosIntegracionTest(ApiPruebasConLimite entorno)
    {
        this.entorno = entorno;
    }

    private static async Task<HttpStatusCode> Ingresar(
        HttpClient cliente,
        string registro,
        string contrasena)
    {
        using var respuesta = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new { registro, contrasena });

        return respuesta.StatusCode;
    }

    [Fact]
    public async Task CincoFallosBloqueanSoloAEseUsuario()
    {
        using var cliente = entorno.CrearCliente();

        for (var intento = 0; intento < 5; intento++)
        {
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                await Ingresar(cliente, "0457", "incorrecta"));
        }

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            await Ingresar(cliente, "0457", "0457"));

        Assert.Equal(
            HttpStatusCode.OK,
            await Ingresar(cliente, "dir01", "dir123"));
    }

    [Fact]
    public async Task LosIngresosCorrectosNoCuentan()
    {
        using var cliente = entorno.CrearCliente();

        for (var intento = 0; intento < 10; intento++)
        {
            Assert.Equal(
                HttpStatusCode.OK,
                await Ingresar(cliente, "admin", "admin123"));
        }
    }
}
