namespace SistemaCPC.Web.Models;

// Datos de la ficha resumida; los que son null no se muestran.
public record FichaAfiliado(decimal Deuda, string? Afiliado = null, string? Estado = null, int? MesesAdeudados = null,
    string? Tribunal = null, decimal? AporteMensual = null);
