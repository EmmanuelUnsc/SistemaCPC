using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class Aviso
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Mensaje { get; set; } = string.Empty;

    public DateOnly FechaPublicacion { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    public int MiembroDirectorioId { get; set; }
    public MiembroDirectorio? MiembroDirectorio { get; set; }
}
