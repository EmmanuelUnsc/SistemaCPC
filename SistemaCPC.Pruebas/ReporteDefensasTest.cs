using SistemaCPC.Api.Models;
using SistemaCPC.Api.Reportes;
using Xunit;

namespace SistemaCPC.Pruebas;

public class ReporteDefensasTest : IDisposable
{
    private readonly ContextoPruebas entorno = new();

    private static Afiliado CrearTribunal(string registro) => new()
    {
        Registro = registro,
        Nombre = $"Tribunal {registro}",
        ContrasenaCifrada = "prueba",
        Rol = Rol.Afiliado,
        EsTribunal = true
    };

    [Fact]
    public async Task SoloIncluyeElPeriodoYCuentaLosTribunalesDistintos()
    {
        var universidad = new Universidad { Nombre = "Universidad de prueba" };
        var primero = CrearTribunal("3001");
        var segundo = CrearTribunal("3002");

        void Agregar(Afiliado tribunal, string oficio, int dia, int mes) =>
            tribunal.Defensas.Add(new Defensa
            {
                NumeroOficio = oficio,
                Universidad = universidad,
                Fecha = new DateOnly(2026, mes, dia)
            });

        Agregar(primero, "ANTES", 28, 2);
        Agregar(primero, "OF-1", 1, 3);
        Agregar(primero, "OF-2", 15, 3);
        Agregar(segundo, "OF-3", 31, 3);
        Agregar(segundo, "DESPUES", 1, 4);

        entorno.Contexto.Afiliados.AddRange(primero, segundo);
        await entorno.Contexto.SaveChangesAsync();
        entorno.Contexto.ChangeTracker.Clear();

        var reporte = await new ServicioReportes().Generar(
            new ReporteDefensas(entorno.Contexto, entorno.Configuracion),
            new DateOnly(2026, 3, 1),
            new DateOnly(2026, 3, 31));

        Assert.Equal(new[] { "OF-1", "OF-2", "OF-3" }, reporte.Filas.Select(f => f[0]));
        Assert.Equal(reporte.Filas.Count, reporte.Totales["Defensas"]);
        Assert.Equal(2, reporte.Totales["Tribunales distintos"]);
    }

    public void Dispose()
    {
        entorno.Dispose();
    }
}
