using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;
using Xunit;

namespace SistemaCPC.Pruebas;

public class RegistroDePagoTest : IDisposable
{
    private readonly ContextoPruebas entorno;

    public RegistroDePagoTest()
    {
        entorno = new ContextoPruebas();
    }

    private async Task<Afiliado> CrearAfiliado(
        int meses, bool dadoDeBaja = false)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var mesActual = new DateOnly(hoy.Year, hoy.Month, 1);
        var inicio = mesActual.AddMonths(1 - meses);

        var afiliado = new Afiliado
        {
            Registro = "3001",
            Nombre = "Afiliado de prueba",
            Carnet = "1234567",
            ContrasenaCifrada = "prueba",
            Rol = Rol.Afiliado,
            FechaAfiliacion = inicio,
            FechaInicioCobro = inicio
        };

        if (dadoDeBaja)
        {
            afiliado.FechaBaja = hoy;
            afiliado.MotivoBaja = "Renuncia";
        }

        entorno.Contexto.Afiliados.Add(afiliado);
        await entorno.Contexto.SaveChangesAsync();

        return afiliado;
    }

    [Fact]
    public async Task MontoDelPagoEsMesesPorAporteVigente()
    {
        var afiliado = await CrearAfiliado(6);

        var servicio = new RegistroPagoPlataforma(
            entorno.Contexto,
            entorno.Configuracion);

        var pago = await servicio.Registrar(afiliado, 3);

        Assert.Equal(105m, pago.Monto);
        Assert.Equal(3, pago.MesesCubiertos);
        Assert.Equal(afiliado.Id, pago.AfiliadoId);
        Assert.Equal(OrigenPago.Plataforma, pago.Origen);

        entorno.Contexto.ChangeTracker.Clear();

        var guardado = await entorno.Contexto.Pagos.SingleAsync();

        Assert.Equal(105m, guardado.Monto);
    }

    [Fact]
    public async Task CorreccionUtilizaPrecioOriginalDelRecibo()
    {
        var afiliado = await CrearAfiliado(6);
        var fecha = DateOnly.FromDateTime(DateTime.Today);

        var pago = new Pago
        {
            NumeroRecibo = "REC-001",
            Fecha = fecha,
            Monto = 50m,
            MesesCubiertos = 2,
            Origen = OrigenPago.Oficina,
            AfiliadoId = afiliado.Id
        };

        entorno.Contexto.Pagos.Add(pago);
        await entorno.Contexto.SaveChangesAsync();

        var servicio = new ServicioPagos(entorno.Contexto);

        await servicio.Corregir(
            pago,
            afiliado,
            4,
            "Correccion de prueba",
            "dir01");

        entorno.Contexto.ChangeTracker.Clear();

        var corregido = await entorno.Contexto.Pagos.SingleAsync();

        Assert.Equal(100m, corregido.Monto);
        Assert.Equal(4, corregido.MesesCubiertos);
        Assert.Equal("REC-001", corregido.NumeroRecibo);
        Assert.Equal(fecha, corregido.Fecha);
        Assert.Equal(OrigenPago.Oficina, corregido.Origen);
        Assert.Equal(afiliado.Id, corregido.AfiliadoId);
    }

    [Fact]
    public async Task AfiliadoConBajaNoPuedePagarMasQueSuDeuda()
    {
        var afiliado = await CrearAfiliado(2, true);

        var servicio = new RegistroPagoPlataforma(
            entorno.Contexto,
            entorno.Configuracion);

        var excepcion = await Assert.ThrowsAsync<ArgumentException>(
            () => servicio.Registrar(afiliado, 3));

        Assert.Contains("dado de baja", excepcion.Message);

        Assert.Equal(0, await entorno.Contexto.Pagos.CountAsync());
    }

    [Fact]
    public async Task AfiliadoConBajaPuedeSaldarSuDeudaExacta()
    {
        var afiliado = await CrearAfiliado(2, true);

        var servicio = new RegistroPagoPlataforma(
            entorno.Contexto,
            entorno.Configuracion);

        var pago = await servicio.Registrar(afiliado, 2);

        Assert.Equal(70m, pago.Monto);
        Assert.Equal(2, pago.MesesCubiertos);

        var estadoDeCuenta = new EstadoDeCuenta(
            entorno.Contexto,
            entorno.Configuracion);

        var resultado = await estadoDeCuenta.ObtenerEstado(
            afiliado.Registro);

        Assert.NotNull(resultado);
        Assert.Equal(0m, resultado.Deuda);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}