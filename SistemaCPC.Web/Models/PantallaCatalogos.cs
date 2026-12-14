namespace SistemaCPC.Web.Models;

public class PantallaCatalogos
{
    public string Tipo { get; set; } = "universidades";
    public List<UniversidadDatos> Universidades { get; set; } = new();
    public List<CatalogoDatos> Elementos { get; set; } = new();
}
