using System.Net;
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

    [Fact]
    public async Task ApiIniciaYPermiteAutenticarAdministrador()
    {
        using var cliente = entorno.CrearCliente();

        var solicitud = new
        {
            registro = "admin",
            contrasena = "admin123"
        };

        using var respuesta = await cliente.PostAsJsonAsync(
            "api/auth/login",
            solicitud);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

        var usuario = await respuesta.Content
            .ReadFromJsonAsync<LoginRespuesta>();

        Assert.NotNull(usuario);
        Assert.Equal("admin", usuario.Registro);
        Assert.Equal(Roles.Superadministrador, usuario.Rol);
        Assert.False(string.IsNullOrWhiteSpace(usuario.Token));
    }
}
