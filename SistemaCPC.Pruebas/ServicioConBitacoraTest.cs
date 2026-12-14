using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;
using Xunit;

namespace SistemaCPC.Pruebas;

public class ServicioConBitacoraTest : IDisposable
{
    private readonly ContextoPruebas entorno;
    private readonly ServicioConBitacora servicio;

    public ServicioConBitacoraTest()
    {
        entorno = new ContextoPruebas();

        var estadoDeCuenta = new EstadoDeCuenta(
            entorno.Contexto,
            entorno.Configuracion);

        servicio = new ServicioConBitacora(
            new ServicioAjustes(entorno.Contexto),
            new ServicioPagos(entorno.Contexto),
            entorno.Contexto,
            estadoDeCuenta);
    }

    private async Task<(Afiliado, Superadministrador)> CrearUsuarios()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var inicio = new DateOnly(hoy.Year, hoy.Month, 1)
            .AddMonths(-3);

        var afiliado = new Afiliado
        {
            Registro = "5001",
            Nombre = "Afiliado de prueba",
            Carnet = "1234567",
            ContrasenaCifrada = "prueba",
            Rol = Rol.Afiliado,
            FechaAfiliacion = inicio,
            FechaInicioCobro = inicio
        };

        var administrador = new Superadministrador
        {
            Registro = "admin-prueba",
            Nombre = "Administrador de prueba",
            ContrasenaCifrada = "prueba",
            Cargo = "Presidencia",
            Rol = Rol.Superadministrador
        };

        entorno.Contexto.Usuarios.AddRange(
            afiliado, administrador);

        await entorno.Contexto.SaveChangesAsync();

        return (afiliado, administrador);
    }

    [Fact]
    public async Task AjusteYBitacoraSeGuardanJuntos()
    {
        var (afiliado, administrador) = await CrearUsuarios();

        var ajuste = new Ajuste
        {
            Tipo = "Descuento",
            Monto = 35m,
            Motivo = "Ajuste de prueba",
            SuperadministradorId = administrador.Id
        };

        await servicio.Registrar(
            ajuste, afiliado, administrador.Registro);

        entorno.Contexto.ChangeTracker.Clear();

        var ajusteGuardado =
            await entorno.Contexto.Ajustes.SingleAsync();

        var bitacora =
            await entorno.Contexto.Bitacora.SingleAsync();

        Assert.Equal(35m, ajusteGuardado.Monto);
        Assert.Equal(afiliado.Id, ajusteGuardado.AfiliadoId);

        Assert.Equal(administrador.Registro, bitacora.Usuario);
        Assert.Equal(140m, bitacora.ValorAnterior);
        Assert.Equal(105m, bitacora.ValorNuevo);

        Assert.Contains("Ajuste de prueba", bitacora.Motivo);
        Assert.Contains(afiliado.Registro, bitacora.Motivo);
    }

    [Fact]
    public async Task FalloEnBitacoraRevierteElAjuste()
    {
        var (afiliado, administrador) = await CrearUsuarios();

        await entorno.Contexto.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER FalloBitacora
            BEFORE INSERT ON Bitacora
            BEGIN
                SELECT RAISE(ABORT, 'Fallo simulado de bitacora');
            END;
            """);

        var ajuste = new Ajuste
        {
            Tipo = "Descuento",
            Monto = 35m,
            Motivo = "Prueba de rollback",
            SuperadministradorId = administrador.Id
        };

        var excepcion = await Assert.ThrowsAsync<DbUpdateException>(
            () => servicio.Registrar(
                ajuste, afiliado, administrador.Registro));

        Assert.Contains(
            "Fallo simulado de bitacora",
            excepcion.InnerException!.Message);

        entorno.Contexto.ChangeTracker.Clear();

        Assert.Empty(await entorno.Contexto.Ajustes.ToListAsync());
        Assert.Empty(await entorno.Contexto.Bitacora.ToListAsync());

        var estadoDeCuenta = new EstadoDeCuenta(
            entorno.Contexto,
            entorno.Configuracion);

        var resultado = await estadoDeCuenta.ObtenerEstado(
            afiliado.Registro);

        Assert.NotNull(resultado);
        Assert.Equal(140m, resultado.Deuda);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}