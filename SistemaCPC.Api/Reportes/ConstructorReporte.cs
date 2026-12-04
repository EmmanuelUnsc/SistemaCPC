using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Configuracion;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;

namespace SistemaCPC.Api.Reportes;

public class Reporte
{
    public string Titulo { get; set; } = string.Empty;
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public List<string> Columnas { get; set; } = new();
    public List<List<string>> Filas { get; set; } = new();
    public Dictionary<string, int> Totales { get; set; } = new();
    public string? TituloGrupos { get; set; }
    public List<GrupoReporte> Grupos { get; set; } = new();
}

public class GrupoReporte
{
    public string Nombre { get; set; } = string.Empty;
    public List<List<string>> Filas { get; set; } = new();
    public Dictionary<string, int> Subtotales { get; set; } = new();
}

// Patrón Builder
public abstract class ConstructorReporte
{
    protected readonly CpcContext Context;
    protected readonly ParametrosSistema Parametros;
    protected readonly Reporte Reporte = new();
    protected readonly DateOnly Hoy = DateOnly.FromDateTime(DateTime.Today);

    protected ConstructorReporte(CpcContext context, ParametrosSistema parametros)
    {
        Context = context;
        Parametros = parametros;
    }

    protected static IEnumerable<Afiliado> PorNumeroDeRegistro(IEnumerable<Afiliado> afiliados) =>
        afiliados
            .OrderBy(a => int.TryParse(a.Registro, out var numero) ? numero : int.MaxValue)
            .ThenBy(a => a.Registro);

    public void DefinirPeriodo(DateOnly? desde, DateOnly? hasta)
    {
        Reporte.Desde = desde;
        Reporte.Hasta = hasta;
    }

    public abstract Task AgregarFilas();

    public abstract void AgregarTotales();

    public Reporte ObtenerReporte() => Reporte;
}

public class ReporteDefensas : ConstructorReporte
{
    private int _tribunales;

    public ReporteDefensas(CpcContext context, ParametrosSistema parametros) : base(context, parametros)
    {
        Reporte.Titulo = "Defensas del período";
        Reporte.Columnas = new() { "Oficio", "Tribunal", "Universidad", "Fecha", "Estado" };
    }

    public override async Task AgregarFilas()
    {
        var desde = Reporte.Desde ?? DateOnly.MinValue;
        var hasta = Reporte.Hasta ?? DateOnly.MaxValue;

        var defensas = await Context.Defensas
            .Include(d => d.Afiliado)
            .Include(d => d.Universidad)
            .Where(d => d.Fecha >= desde && d.Fecha <= hasta)
            .OrderBy(d => d.Fecha)
            .ToListAsync();

        // Patrón Iterator: lo da C# con foreach y LINQ
        foreach (var d in defensas)
        {
            Reporte.Filas.Add(new() { d.NumeroOficio, $"{d.Afiliado!.Registro} - {d.Afiliado.Nombre}", d.Universidad!.Nombre,
                d.Fecha.ToString("dd/MM/yyyy"), Texto(d.Estado) });
        }

        _tribunales = defensas.Select(d => d.AfiliadoId).Distinct().Count();

        Reporte.TituloGrupos = "Defensas por tribunal";
        Reporte.Grupos = Reporte.Filas
            .GroupBy(f => f[1])
            .Select(g => new GrupoReporte
            {
                Nombre = g.Key,
                Filas = g.ToList(),
                Subtotales = new() { ["Defensas"] = g.Count(), ["Por pagar"] = g.Count(f => f[4] == PorPagar) }
            })
            .OrderByDescending(g => g.Filas.Count)
            .ThenBy(g => int.TryParse(g.Nombre.Split(" - ")[0], out var numero) ? numero : int.MaxValue)
            .ThenBy(g => g.Nombre)
            .ToList();
    }

    private static string Texto(EstadoDefensa estado) => estado == EstadoDefensa.PorPagar ? PorPagar : estado.ToString();

    private const string PorPagar = "Por pagar";

    public override void AgregarTotales()
    {
        Reporte.Totales["Defensas"] = Reporte.Filas.Count;
        Reporte.Totales["Tribunales distintos"] = _tribunales;
        Reporte.Totales["Por pagar"] = Reporte.Filas.Count(f => f[4] == PorPagar);
    }
}

public class ReporteAfiliadosPorEstado : ConstructorReporte
{
    private readonly EstadoDeCuenta _estadoDeCuenta;

    public ReporteAfiliadosPorEstado(CpcContext context, ParametrosSistema parametros, EstadoDeCuenta estadoDeCuenta)
        : base(context, parametros)
    {
        _estadoDeCuenta = estadoDeCuenta;
        Reporte.Titulo = "Afiliados por estado";
        Reporte.Columnas = new() { "Registro", "Nombre", "Estado", "Deuda (Bs)" };
    }

    public override async Task AgregarFilas()
    {
        var afiliados = await Context.Afiliados.Include(a => a.Pagos).Include(a => a.Ajustes).ToListAsync();

        foreach (var a in PorNumeroDeRegistro(afiliados))
        {
            var resumen = _estadoDeCuenta.Resumir(a);
            Reporte.Filas.Add(new() { a.Registro, a.Nombre, resumen.Estado.ToString(), resumen.Deuda.ToString("0.00") });
        }
    }

    public override void AgregarTotales()
    {
        foreach (var estado in Enum.GetNames<EstadoAfiliado>())
        {
            Reporte.Totales[estado] = Reporte.Filas.Count(f => f[2] == estado);
        }
    }
}

public class MatrizAfiliados : ConstructorReporte
{
    private readonly EstadoDeCuenta _estadoDeCuenta;

    public MatrizAfiliados(CpcContext context, ParametrosSistema parametros, EstadoDeCuenta estadoDeCuenta)
        : base(context, parametros)
    {
        _estadoDeCuenta = estadoDeCuenta;
        Reporte.Titulo = "Matriz de afiliados";
        Reporte.Columnas = new() { "Registro", "Nombre", "Afiliación", "Contacto", "Profesión", "Estado", "Deuda (Bs)", "Meses" };
    }

    public override async Task AgregarFilas()
    {
        var afiliados = await Context.Afiliados.Include(a => a.Pagos).Include(a => a.Ajustes).ToListAsync();

        foreach (var a in PorNumeroDeRegistro(afiliados))
        {
            var resumen = _estadoDeCuenta.Resumir(a);
            var contacto = string.Join(" / ", new[] { a.Telefono, a.Correo }.Where(c => !string.IsNullOrWhiteSpace(c)));
            Reporte.Filas.Add(new() { a.Registro, a.Nombre, a.FechaAfiliacion.ToString("dd/MM/yyyy"), contacto,
                a.Profesion ?? string.Empty, resumen.Estado.ToString(), resumen.Deuda.ToString("0.00"),
                resumen.MesesAdeudados.ToString() });
        }
    }

    public override void AgregarTotales()
    {
        Reporte.Totales["Afiliados"] = Reporte.Filas.Count;
    }
}

// Patrón Builder: director
public class ServicioReportes
{
    public async Task<Reporte> Generar(ConstructorReporte constructor, DateOnly? desde, DateOnly? hasta)
    {
        constructor.DefinirPeriodo(desde, hasta);
        await constructor.AgregarFilas();
        constructor.AgregarTotales();
        return constructor.ObtenerReporte();
    }
}
