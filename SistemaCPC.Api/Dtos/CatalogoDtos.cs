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

public class CatalogoSolicitud
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre tiene como máximo 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}

public record UniversidadRespuesta(int Id, string Nombre, string? Direccion, string? Autoridad, string? Cargo, int Defensas);

public record CatalogoRespuesta(int Id, string Nombre, int Defensas);
