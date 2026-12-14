using SistemaCPC.Api.Models;
using SistemaCPC.Api.Dtos;
using SistemaCPC.Api.Validaciones;
using Xunit;

namespace SistemaCPC.Pruebas;

public class ValidadorDefensaTest : IDisposable
{
    private readonly ContextoPruebas entorno;

    public ValidadorDefensaTest()
    {
        entorno = new ContextoPruebas();
    }

    private ValidadorDefensa CrearCadena()
    {
        var cadena = new ValidadorCatalogos(
            entorno.Contexto);

        cadena.Siguiente(
            new ValidadorOficioUnico(entorno.Contexto))
            .Siguiente(
                new ValidadorTribunalHabilitado(entorno.Contexto));

        return cadena;
    }

    private async Task<Universidad> CrearUniversidad()
    {
        var universidad = new Universidad
        {
            Nombre = "Universidad de prueba"
        };

        entorno.Contexto.Universidades.Add(universidad);
        await entorno.Contexto.SaveChangesAsync();

        return universidad;
    }

    private async Task<Afiliado> CrearAfiliado(bool esTribunal)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var afiliado = new Afiliado
        {
            Registro = "4001",
            Nombre = "Afiliado de prueba",
            Carnet = "1234567",
            ContrasenaCifrada = "prueba",
            Rol = Rol.Afiliado,
            EsTribunal = esTribunal,
            FechaAfiliacion = hoy,
            FechaInicioCobro = hoy
        };

        entorno.Contexto.Afiliados.Add(afiliado);
        await entorno.Contexto.SaveChangesAsync();

        return afiliado;
    }

    [Fact]
    public async Task UniversidadFueraDelCatalogoEsRechazada()
    {
        var afiliado = await CrearAfiliado(true);

        var solicitud = new SolicitudDefensa
        {
            NumeroOficio = "OF-001",
            UniversidadId = 9999,
            RegistroTribunal = afiliado.Registro,
            Fecha = DateOnly.FromDateTime(DateTime.Today)
        };

        var cadena = CrearCadena();

        var resultado = await cadena.Validar(solicitud);

        Assert.NotNull(resultado);
        Assert.Contains("no está en el catálogo", resultado.Mensaje);
        Assert.Equal("UniversidadId", resultado.Campo);
        Assert.False(resultado.EsConflicto);
    }

    [Fact]
    public async Task NumeroDeOficioRepetidoGeneraConflicto()
    {
        var universidad = await CrearUniversidad();
        var afiliado = await CrearAfiliado(true);

        var defensa = new Defensa
        {
            NumeroOficio = "OF-002",
            UniversidadId = universidad.Id,
            AfiliadoId = afiliado.Id,
            Fecha = DateOnly.FromDateTime(DateTime.Today),
            Estado = EstadoDefensa.PorPagar
        };

        entorno.Contexto.Defensas.Add(defensa);
        await entorno.Contexto.SaveChangesAsync();

        var solicitud = new SolicitudDefensa
        {
            NumeroOficio = "OF-002",
            UniversidadId = universidad.Id,
            RegistroTribunal = afiliado.Registro,
            Fecha = DateOnly.FromDateTime(DateTime.Today)
        };

        var cadena = CrearCadena();

        var resultado = await cadena.Validar(solicitud);

        Assert.NotNull(resultado);
        Assert.True(resultado.EsConflicto);
        Assert.Contains("ya fue registrado", resultado.Mensaje);
        Assert.Equal("NumeroOficio", resultado.Campo);
    }

    [Fact]
    public async Task TribunalNoHabilitadoEsRechazado()
    {
        var universidad = await CrearUniversidad();
        var afiliado = await CrearAfiliado(false);

        var solicitud = new SolicitudDefensa
        {
            NumeroOficio = "OF-003",
            UniversidadId = universidad.Id,
            RegistroTribunal = afiliado.Registro,
            Fecha = DateOnly.FromDateTime(DateTime.Today)
        };

        var cadena = CrearCadena();

        var resultado = await cadena.Validar(solicitud);

        Assert.NotNull(resultado);
        Assert.Contains("no está habilitado", resultado.Mensaje);
        Assert.Equal("RegistroTribunal", resultado.Campo);
        Assert.False(resultado.EsConflicto);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}
