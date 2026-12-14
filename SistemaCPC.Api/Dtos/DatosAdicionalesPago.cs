using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public abstract class DatosAdicionalesPago
{
    [StringLength(200, ErrorMessage = "El detalle tiene como máximo 200 caracteres.")]
    public string? Detalle { get; set; }

    [StringLength(80, ErrorMessage = "La universidad tiene como máximo 80 caracteres.")]
    public string? Universidad { get; set; }
}
