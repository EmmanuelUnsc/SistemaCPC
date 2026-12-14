using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class BajaSolicitud
{
    [Required(ErrorMessage = "El motivo de la baja es obligatorio.")]
    [RegularExpression("^(Renuncia|Fallecimiento)$", ErrorMessage = "El motivo de la baja es Renuncia o Fallecimiento.")]
    public string Motivo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de la baja es obligatoria.")]
    public DateOnly? Fecha { get; set; }
}
