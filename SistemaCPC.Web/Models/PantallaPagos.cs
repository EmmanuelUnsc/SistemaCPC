namespace SistemaCPC.Web.Models;

public class PantallaPagos
{
    public string? Registro { get; set; }
    public EstadoCuenta? Afiliado { get; set; }
    public List<PagoRegistrado> Pagos { get; set; } = new();
}
