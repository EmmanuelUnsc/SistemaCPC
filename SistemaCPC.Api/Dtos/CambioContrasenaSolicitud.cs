using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class CambioContrasenaSolicitud
{
    [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
    public string ContrasenaActual { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña nueva es obligatoria.")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "La contraseña nueva debe tener entre 8 y 100 caracteres.")]
    [RegularExpression(
        @"(?s)\A(?=.*\p{L})(?=.*\p{Nd}).+\z",
        ErrorMessage = "La contraseña nueva debe contener al menos una letra y un número.")]
    public string ContrasenaNueva { get; set; } = string.Empty;

    [Required(ErrorMessage = "La confirmación de la contraseña es obligatoria.")]
    [Compare(nameof(ContrasenaNueva),
        ErrorMessage = "La confirmación no coincide con la contraseña nueva.")]
    public string Confirmacion { get; set; } = string.Empty;
}
