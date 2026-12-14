using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;
using Xunit;

namespace SistemaCPC.Pruebas;

public class EstadoDeCuentaTests : IDisposable
{
    private readonly ContextoPruebas entorno;
    private readonly EstadoDeCuenta servicio;

    public EstadoDeCuentaTests()
    {
        entorno = new ContextoPruebas();

        servicio = new EstadoDeCuenta(
            entorno.Contexto,
            entorno.Configuracion);
    }

    private static Afiliado CrearAfiliado(int meses)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var mesActual = new DateOnly(hoy.Year, hoy.Month, 1);

        var inicio = mesActual.AddMonths(1 - meses);

        return new Afiliado
        {
            Registro = "1001",
            Nombre = "Afiliado de prueba",
            Carnet = "1234567",
            Rol = Rol.Afiliado,
            FechaAfiliacion = inicio,
            FechaInicioCobro = inicio
        };
    }

    [Fact]
    public void CalculaDeudaDescontandoPagosYAjustes()
    {
        var afiliado = CrearAfiliado(4);

        afiliado.Pagos.Add(new Pago
        {
            Monto = 35m,
            MesesCubiertos = 1
        });

        afiliado.Ajustes.Add(new Ajuste
        {
            Monto = 10m,
            Motivo = "Ajuste de prueba"
        });

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(95m, resultado.Deuda);
        Assert.Equal(3, resultado.MesesAdeudados);
    }

    [Fact]
    public void AfiliadoConDeudaDe140EsActivo()
    {
        var afiliado = CrearAfiliado(4);

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(140m, resultado.Deuda);
        Assert.Equal(EstadoAfiliado.Activo, resultado.Estado);
    }

    [Fact]
    public void AfiliadoConDeudaDe175EsInactivo()
    {
        var afiliado = CrearAfiliado(5);

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(175m, resultado.Deuda);
        Assert.Equal(EstadoAfiliado.Inactivo, resultado.Estado);
    }

    [Fact]
    public void PagoSuperiorALaDeudaGeneraSaldoAFavor()
    {
        var afiliado = CrearAfiliado(2);

        afiliado.Pagos.Add(new Pago
        {
            Monto = 105m,
            MesesCubiertos = 3
        });

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(-35m, resultado.Deuda);
        Assert.Equal(0, resultado.MesesAdeudados);
    }

    [Fact]
    public void AfiliadoRenunciadoNoAcumulaDeudaDespuesDeLaBaja()
    {
        var afiliado = CrearAfiliado(6);

        afiliado.FechaBaja =
            afiliado.FechaInicioCobro.AddMonths(2);

        afiliado.MotivoBaja = "Renuncia";

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(105m, resultado.Deuda);
        Assert.Equal(3, resultado.MesesAdeudados);
        Assert.Equal(EstadoAfiliado.Renunciado, resultado.Estado);
    }

    [Fact]
    public void AfiliadoFallecidoNoAcumulaDeudaDespuesDeLaBaja()
    {
        var afiliado = CrearAfiliado(6);

        afiliado.FechaBaja =
            afiliado.FechaInicioCobro.AddMonths(2);

        afiliado.MotivoBaja = "Fallecimiento";

        var resultado = servicio.Resumir(afiliado);

        Assert.Equal(105m, resultado.Deuda);
        Assert.Equal(3, resultado.MesesAdeudados);
        Assert.Equal(EstadoAfiliado.Fallecido, resultado.Estado);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}
