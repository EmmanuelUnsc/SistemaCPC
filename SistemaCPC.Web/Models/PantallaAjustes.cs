namespace SistemaCPC.Web.Models;

public class PantallaAjustes
{
    public string? Registro { get; set; }
    public EstadoCuenta? Afiliado { get; set; }
    public List<RegistroBitacora> Bitacora { get; set; } = new();
}
