using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class ParametrosSolicitud
{
    [Range(0.01, 10000, ErrorMessage = "El aporte mensual debe ser mayor a 0.")]
    public decimal AporteMensual { get; set; }

    [Range(0.01, 10000, ErrorMessage = "El monto por defensa debe ser mayor a 0.")]
    public decimal MontoPorDefensa { get; set; }

    [Range(1, 120, ErrorMessage = "El umbral de inactividad va de 1 a 120 cuotas.")]
    public int UmbralInactividad { get; set; }

    [Range(0, 100, ErrorMessage = "El tope de defensas por mes va de 0 (sin tope) a 100.")]
    public int TopeDefensasMes { get; set; }
}
