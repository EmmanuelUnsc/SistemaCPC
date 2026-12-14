using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class UniversidadSolicitud
{
    [Required(ErrorMessage = "El nombre de la universidad es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre de la universidad tiene como máximo 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "La dirección tiene como máximo 200 caracteres.")]
    public string? Direccion { get; set; }

    [StringLength(120, ErrorMessage = "La autoridad tiene como máximo 120 caracteres.")]
    public string? Autoridad { get; set; }

    [StringLength(120, ErrorMessage = "El cargo tiene como máximo 120 caracteres.")]
    public string? Cargo { get; set; }
}
