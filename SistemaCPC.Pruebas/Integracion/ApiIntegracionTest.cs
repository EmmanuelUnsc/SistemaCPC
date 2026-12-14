using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SistemaCPC.Api.Dtos;
using SistemaCPC.Api.Seguridad;
using Xunit;

namespace SistemaCPC.Pruebas.Integracion;

[Trait("Categoria", "Integracion")]
public class ApiIntegracionTest : IClassFixture<ApiPruebas>
{
    private readonly ApiPruebas entorno;

    public ApiIntegracionTest(ApiPruebas entorno)
    {
        this.entorno = entorno;
    }

    private async Task Autenticar(
        HttpClient cliente,
        string registro,
        string contrasena)
    {
        using var respuesta = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new { registro, contrasena });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var usuario = await respuesta.Content
            .ReadFromJsonAsync<LoginRespuesta>();

        Assert.NotNull(usuario);
        Assert.False(string.IsNullOrWhiteSpace(usuario.Token));

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", usuario.Token);
    }

    // PRUEBA 1: Autenticacion correcta.

    [Fact]
    public async Task ApiIniciaYPermiteAutenticarAdministrador()
    {
        using var cliente = entorno.CrearCliente();

        using var respuesta = await cliente.PostAsJsonAsync(
            "api/auth/login",
            new
            {
                registro = "admin",
                contrasena = "admin123"
            });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var usuario = await respuesta.Content
            .ReadFromJsonAsync<LoginRespuesta>();

        Assert.NotNull(usuario);
        Assert.Equal("admin", usuario.Registro);
        Assert.Equal(Roles.Superadministrador, usuario.Rol);
        Assert.False(string.IsNullOrWhiteSpace(usuario.Token));
    }

    // PRUEBA 2: Solicitud sin token.

    [Fact]
    public async Task SinTokenDevuelve401()
    {
        using var cliente = entorno.CrearCliente();

        using var respuesta =
            await cliente.GetAsync("api/afiliados");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            respuesta.StatusCode);
    }

    // PRUEBA 3: Token invalido.

    [Fact]
    public async Task TokenInvalidoDevuelve401()
    {
        using var cliente = entorno.CrearCliente();

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", "token-invalido");

        using var respuesta =
            await cliente.GetAsync("api/afiliados");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            respuesta.StatusCode);
    }

    // PRUEBA 4: Afiliado intenta consultar todos los afiliados.

    [Fact]
    public async Task AfiliadoNoPuedeListarAfiliados()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "0457", "0457");

        using var respuesta =
            await cliente.GetAsync("api/afiliados");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            respuesta.StatusCode);
    }

    // PRUEBA 5: Afiliado consulta una cuenta ajena.

    [Fact]
    public async Task AfiliadoNoPuedeConsultarOtraCuenta()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "0457", "0457");

        using var respuesta =
            await cliente.GetAsync("api/estado-cuenta/0458");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            respuesta.StatusCode);
    }

    // PRUEBA 6: Directorio intenta registrar un ajuste.

    [Fact]
    public async Task DirectorioNoPuedeRegistrarAjustes()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "dir01", "dir123");

        var ajuste = new
        {
            registro = "0457",
            tipo = "Descuento",
            monto = 35m,
            motivo = "Ajuste de prueba"
        };

        using var respuesta = await cliente.PostAsJsonAsync(
            "api/ajustes", ajuste);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            respuesta.StatusCode);
    }

    // PRUEBA 7: Administrador registra un ajuste sin motivo.

    [Fact]
    public async Task AjusteSinMotivoDevuelve400()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "admin", "admin123");

        var ajuste = new
        {
            registro = "0457",
            tipo = "Descuento",
            monto = 35m,
            motivo = ""
        };

        using var respuesta = await cliente.PostAsJsonAsync(
            "api/ajustes", ajuste);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            respuesta.StatusCode);
    }

    // PRUEBA 8: Afiliado inexistente.

    [Fact]
    public async Task AfiliadoInexistenteDevuelve404()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "dir01", "dir123");

        using var respuesta =
            await cliente.GetAsync("api/afiliados/999999");

        Assert.Equal(
            HttpStatusCode.NotFound,
            respuesta.StatusCode);
    }

    // PRUEBA 9: Numero de oficio duplicado.

    [Fact]
    public async Task OficioDuplicadoDevuelve409()
    {
        using var cliente = entorno.CrearCliente();

        await Autenticar(cliente, "dir01", "dir123");

        var universidades = await cliente.GetFromJsonAsync<
            List<UniversidadRespuesta>>(
                "api/catalogos/universidades");

        Assert.NotNull(universidades);
        Assert.NotEmpty(universidades);

        var solicitud = new SolicitudDefensa
        {
            NumeroOficio =
                "INT-" + Guid.NewGuid().ToString("N")[..20],

            UniversidadId = universidades[0].Id,
            Carta = "Carta de prueba",
            Fecha = DateOnly.FromDateTime(DateTime.Today),
            RegistroTribunal = "0457"
        };

        using var primera = await cliente.PostAsJsonAsync(
            "api/defensas", solicitud);

        Assert.Equal(
            HttpStatusCode.OK,
            primera.StatusCode);

        using var segunda = await cliente.PostAsJsonAsync(
            "api/defensas", solicitud);

        Assert.Equal(
            HttpStatusCode.Conflict,
            segunda.StatusCode);
    }
}
