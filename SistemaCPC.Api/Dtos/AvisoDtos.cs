using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class AvisoSolicitud
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(120, ErrorMessage = "El título tiene como máximo 120 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El mensaje es obligatorio.")]
    [StringLength(1000, ErrorMessage = "El mensaje tiene como máximo 1000 caracteres.")]
    public string Mensaje { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    public DateOnly? FechaVencimiento { get; set; }
}

public record AvisoRespuesta(int Id, string Titulo, string Mensaje, DateOnly FechaPublicacion, DateOnly FechaVencimiento,
    string PublicadoPor);
