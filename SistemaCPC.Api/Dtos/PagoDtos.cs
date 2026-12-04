using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class PagoPlataformaSolicitud
{
    [Range(1, 120, ErrorMessage = "Los meses cubiertos van de 1 a 120.")]
    public int MesesCubiertos { get; set; }
}

public class PagoOficinaSolicitud : DatosAdicionalesPago
{
    [Required(ErrorMessage = "El registro del afiliado es obligatorio.")]
    public string Registro { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de recibo es obligatorio.")]
    [StringLength(20, ErrorMessage = "El número de recibo tiene como máximo 20 caracteres.")]
    public string NumeroRecibo { get; set; } = string.Empty;

    public DateOnly? Fecha { get; set; }

    [Range(1, 120, ErrorMessage = "Los meses cubiertos van de 1 a 120.")]
    public int MesesCubiertos { get; set; }
}

public class CorreccionPagoSolicitud : DatosAdicionalesPago
{
    [Range(1, 120, ErrorMessage = "Los meses cubiertos van de 1 a 120.")]
    public int MesesCubiertos { get; set; }

    [Required(ErrorMessage = "El motivo de la corrección es obligatorio.")]
    [StringLength(150, ErrorMessage = "El motivo tiene como máximo 150 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}

public abstract class DatosAdicionalesPago
{
    [StringLength(200, ErrorMessage = "El detalle tiene como máximo 200 caracteres.")]
    public string? Detalle { get; set; }

    [StringLength(80, ErrorMessage = "La universidad tiene como máximo 80 caracteres.")]
    public string? Universidad { get; set; }
}

public record PagoRespuesta(string NumeroRecibo, DateOnly Fecha, decimal Monto, int MesesCubiertos, string Origen,
    string? Detalle, string? Universidad);
