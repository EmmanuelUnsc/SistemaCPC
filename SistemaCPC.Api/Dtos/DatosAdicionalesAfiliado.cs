using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public abstract class DatosAdicionalesAfiliado
{
    [StringLength(20, ErrorMessage = "El género tiene como máximo 20 caracteres.")]
    public string? Genero { get; set; }

    [StringLength(30, ErrorMessage = "El teléfono tiene como máximo 30 caracteres.")]
    public string? Telefono { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(120, ErrorMessage = "El correo tiene como máximo 120 caracteres.")]
    public string? Correo { get; set; }

    [StringLength(100, ErrorMessage = "La profesión tiene como máximo 100 caracteres.")]
    public string? Profesion { get; set; }

    [StringLength(80, ErrorMessage = "La universidad de egreso tiene como máximo 80 caracteres.")]
    public string? UniversidadEgreso { get; set; }

    [StringLength(200, ErrorMessage = "Los títulos tienen como máximo 200 caracteres.")]
    public string? Titulos { get; set; }

    [StringLength(30, ErrorMessage = "El grado académico tiene como máximo 30 caracteres.")]
    public string? Grado { get; set; }

    [StringLength(100, ErrorMessage = "La documentación tiene como máximo 100 caracteres.")]
    public string? Documentacion { get; set; }

    [StringLength(100, ErrorMessage = "La carrera del tribunal tiene como máximo 100 caracteres.")]
    public string? TribunalCarrera { get; set; }

    [StringLength(80, ErrorMessage = "La universidad del tribunal tiene como máximo 80 caracteres.")]
    public string? TribunalUniversidad { get; set; }

    public bool TallerAprobado { get; set; }

    [StringLength(300, ErrorMessage = "La observación del tribunal tiene como máximo 300 caracteres.")]
    public string? ObservacionTribunal { get; set; }
}
