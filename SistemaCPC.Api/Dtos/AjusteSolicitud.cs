using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class AjusteSolicitud
{
    [Required(ErrorMessage = "El registro del afiliado es obligatorio.")]
    public string Registro { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo de ajuste es obligatorio.")]
    [StringLength(40, ErrorMessage = "El tipo tiene como máximo 40 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    [Range(-100000, 100000, ErrorMessage = "El monto está fuera de rango.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    // 200 y no los 300 de la tabla: la bitácora guarda el motivo junto con el tipo y el registro, en 300 caracteres.
    [StringLength(200, ErrorMessage = "El motivo tiene como máximo 200 caracteres.")]
    public string Motivo { get; set; } = string.Empty;
}
