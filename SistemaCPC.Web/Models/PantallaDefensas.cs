namespace SistemaCPC.Web.Models;

public class PantallaDefensas
{
    public List<DefensaDatos> Defensas { get; set; } = new();
    public List<AfiliadoDatos> Tribunales { get; set; } = new();
    public List<UniversidadDatos> Universidades { get; set; } = new();
    public List<CatalogoDatos> Carreras { get; set; } = new();
    public List<CatalogoDatos> Modalidades { get; set; } = new();
    public int TopeDefensasMes { get; set; }
}
