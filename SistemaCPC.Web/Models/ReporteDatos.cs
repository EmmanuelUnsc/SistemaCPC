namespace SistemaCPC.Web.Models;

public class ReporteDatos
{
    public string Titulo { get; set; } = string.Empty;
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public List<string> Columnas { get; set; } = new();
    public List<List<string>> Filas { get; set; } = new();
    public Dictionary<string, int> Totales { get; set; } = new();
}
