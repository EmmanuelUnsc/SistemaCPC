using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class CorreccionPagoSolicitud : DatosAdicionalesPago
{
    [Range(1, 120, ErrorMessage = "Los meses cubiertos van de 1 a 120.")]
    public int MesesCubiertos { get; set; }

    [Required(ErrorMessage = "El motivo de la corrección es obligatorio.")]
    [StringLength(150, ErrorMessage = "El motivo tiene como máximo 150 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}
