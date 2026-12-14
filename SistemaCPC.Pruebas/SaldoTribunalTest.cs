using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;
using Xunit;

namespace SistemaCPC.Pruebas;

public class SaldoTribunalTest : IDisposable
{
    private readonly ContextoPruebas entorno;
    private readonly EstadoDeCuenta servicio;

    public SaldoTribunalTest()
    {
        entorno = new ContextoPruebas();

        servicio = new EstadoDeCuenta(
            entorno.Contexto,
            entorno.Configuracion);
    }

    private async Task<Afiliado> CrearTribunal(
        int meses,
        int cantidadDefensas,
        decimal montoPagado = 0m)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var mesActual = new DateOnly(hoy.Year, hoy.Month, 1);
        var inicio = mesActual.AddMonths(1 - meses);

        var universidad = new Universidad
        {
            Nombre = "Universidad de prueba"
        };

        var afiliado = new Afiliado
        {
            Registro = "2001",
            Nombre = "Tribunal de prueba",
            Carnet = "7654321",
            ContrasenaCifrada = "prueba",
            Rol = Rol.Afiliado,
            EsTribunal = true,
            FechaAfiliacion = inicio,
            FechaInicioCobro = inicio
        };

        for (int i = 1; i <= cantidadDefensas; i++)
        {
            afiliado.Defensas.Add(new Defensa
            {
                NumeroOficio = $"OF-{i:000}",
                Universidad = universidad,
                Fecha = hoy,
                Estado = EstadoDefensa.PorPagar
            });
        }

        if (montoPagado > 0)
        {
            afiliado.Pagos.Add(new Pago
            {
                NumeroRecibo = "REC-001",
                Fecha = hoy,
                Monto = montoPagado,
                MesesCubiertos = (int)(montoPagado / 35m)
            });
        }

        entorno.Contexto.Afiliados.Add(afiliado);

        await entorno.Contexto.SaveChangesAsync();

        entorno.Contexto.ChangeTracker.Clear();

        return afiliado;
    }

    [Fact]
    public async Task DosDefensasPendientesGeneranSaldoDe416()
    {
        var afiliado = await CrearTribunal(1, 2, 35m);

        var resultado = await servicio.ObtenerSaldoTribunal(
            afiliado.Registro);

        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.DefensasPorPagar);
        Assert.Equal(416m, resultado.MontoPorCobrar);
        Assert.Equal(0m, resultado.DeudaAportes);
        Assert.Equal(416m, resultado.SaldoNeto);
    }

    [Fact]
    public async Task SaldoNetoDescuentaLaDeudaDeAportes()
    {
        var afiliado = await CrearTribunal(2, 1);

        var resultado = await servicio.ObtenerSaldoTribunal(
            afiliado.Registro);

        Assert.NotNull(resultado);
        Assert.Equal(1, resultado.DefensasPorPagar);
        Assert.Equal(208m, resultado.MontoPorCobrar);
        Assert.Equal(70m, resultado.DeudaAportes);
        Assert.Equal(138m, resultado.SaldoNeto);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}
