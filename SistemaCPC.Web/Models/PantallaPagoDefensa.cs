namespace SistemaCPC.Web.Models;

public class PantallaPagoDefensa
{
    public List<DefensaDatos> PorPagar { get; set; } = new();
    public List<DefensaDatos> Pagadas { get; set; } = new();
    public decimal MontoPorDefensa { get; set; }
}
