using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SistemaCPC.Api.Dtos;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

[Trait("Categoria", "Integracion")]
public class ContrasenaIntegracionTest
    : IClassFixture<ApiPruebas>
{
    private readonly ApiPruebas entorno;

    private const string ClaveInicial = "1234567";

    public ContrasenaIntegracionTest(ApiPruebas entorno)
    {
        this.entorno = entorno;
    }

    private async Task<LoginRespuesta> Autenticar(
        HttpClient cliente,
        string registro,
        string contrasena)
    {
        using var respuesta = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new { registro, contrasena });

        Assert.Equal(
            HttpStatusCode.OK,
            respuesta.StatusCode);

        var usuario = await respuesta.Content
            .ReadFromJsonAsync<LoginRespuesta>();

        Assert.NotNull(usuario);

        Assert.False(
            string.IsNullOrWhiteSpace(usuario.Token));

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", usuario.Token);

        return usuario;
    }

    private async Task<string> CrearAfiliado()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "dir01", "dir123");

        var registro =
            "P-" + Guid.NewGuid().ToString("N")[..16];

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var solicitud = new AfiliadoSolicitud
        {
            Registro = registro,
            Nombre = "Afiliado prueba de contrasena",
            Carnet = ClaveInicial,
            Contrasena = ClaveInicial,
            FechaAfiliacion = hoy,
            FechaInicioCobro = hoy,
            EsTribunal = false
        };

        using var respuesta = await cliente.PostAsJsonAsync(
            "api/afiliados", solicitud);

        Assert.Equal(
            HttpStatusCode.Created,
            respuesta.StatusCode);

        return registro;
    }

    [Theory]
    [InlineData("abc12")]
    [InlineData("12345678")]
    [InlineData("abcdefgh")]
    public async Task ContrasenaDebilDevuelve400(
        string contrasenaDebil)
    {
        var registro = await CrearAfiliado();

        using var cliente = entorno.CrearCliente();

        var usuario = await Autenticar(
            cliente, registro, ClaveInicial);

        Assert.True(usuario.DebeCambiarContrasena);

        using var respuesta = await cliente.PutAsJsonAsync(
            "api/auth/contrasena",
            new
            {
                contrasenaActual = ClaveInicial,
                contrasenaNueva = contrasenaDebil,
                confirmacion = contrasenaDebil
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            respuesta.StatusCode);

        var usuarioPosterior = await Autenticar(
            cliente, registro, ClaveInicial);

        Assert.True(
            usuarioPosterior.DebeCambiarContrasena);
    }

    [Fact]
    public async Task CambioCorrectoEliminaLaMarca()
    {
        var registro = await CrearAfiliado();

        using var cliente = entorno.CrearCliente();

        var usuario = await Autenticar(
            cliente, registro, ClaveInicial);

        Assert.True(usuario.DebeCambiarContrasena);

        const string nuevaContrasena = "clave2026";

        using var respuesta = await cliente.PutAsJsonAsync(
            "api/auth/contrasena",
            new
            {
                contrasenaActual = ClaveInicial,
                contrasenaNueva = nuevaContrasena,
                confirmacion = nuevaContrasena
            });

        Assert.Equal(
            HttpStatusCode.OK,
            respuesta.StatusCode);

        using var nuevoCliente = entorno.CrearCliente();

        var usuarioActualizado = await Autenticar(
            nuevoCliente, registro, nuevaContrasena);

        Assert.False(
            usuarioActualizado.DebeCambiarContrasena);

        using var clienteAnterior = entorno.CrearCliente();

        using var respuestaAnterior =
            await clienteAnterior.PostAsJsonAsync(
                "api/auth/login",
                new
                {
                    registro,
                    contrasena = ClaveInicial
                });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            respuestaAnterior.StatusCode);
    }
}