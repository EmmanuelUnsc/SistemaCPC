using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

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
