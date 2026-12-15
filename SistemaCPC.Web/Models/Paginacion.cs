namespace SistemaCPC.Web.Models;

// Página que se muestra de una lista larga; la vista parcial _Paginacion dibuja la navegación.
public record Paginacion(int Pagina, int Paginas, int Total, string Accion, int PorPagina)
{
    public const int Tamano = 20;

    public int Desde => Total == 0 ? 0 : (Pagina - 1) * PorPagina + 1;
    public int Hasta => Math.Min(Pagina * PorPagina, Total);

    public static Paginacion Crear(int total, int pagina, string accion, int porPagina = Tamano)
    {
        var paginas = Math.Max(1, (int)Math.Ceiling(total / (double)porPagina));
        return new Paginacion(Math.Clamp(pagina, 1, paginas), paginas, total, accion, porPagina);
    }

    public List<T> Tomar<T>(List<T> elementos) => elementos.Skip((Pagina - 1) * PorPagina).Take(PorPagina).ToList();
}
