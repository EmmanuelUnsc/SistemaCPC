namespace SistemaCPC.Web.Models;

public class PantallaReporte
{
    public ReporteDatos? Reporte { get; set; }
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
}
