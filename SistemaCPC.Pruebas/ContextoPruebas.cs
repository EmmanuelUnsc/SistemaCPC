using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Configuracion;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Models;

namespace SistemaCPC.Pruebas;

public sealed class ContextoPruebas : IDisposable
{
    private readonly SqliteConnection conexion;

    public CpcContext Contexto { get; }
    public ParametrosSistema Configuracion { get; }

    public ContextoPruebas()
    {
        conexion = new SqliteConnection("DataSource=:memory:");
        conexion.Open();

        var opciones = new DbContextOptionsBuilder<CpcContext>()
            .UseSqlite(conexion)
            .Options;

        Contexto = new CpcContext(opciones);
        Contexto.Database.EnsureCreated();

        var parametros = new Parametros
        {
            AporteMensual = 35m,
            MontoPorDefensa = 208m,
            UmbralInactividad = 4,
            TopeDefensasMes = 0
        };

        Contexto.Parametros.Add(parametros);
        Contexto.SaveChanges();

        Configuracion = new ParametrosSistema();
        Configuracion.Cargar(parametros);
    }

    public void Dispose()
    {
        Contexto.Dispose();
        conexion.Dispose();
    }
}
