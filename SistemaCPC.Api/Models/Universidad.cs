using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class Universidad : IElementoCatalogo
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Direccion { get; set; }

    [StringLength(120)]
    public string? Autoridad { get; set; }

    [StringLength(120)]
    public string? Cargo { get; set; }

    public List<Defensa> Defensas { get; set; } = new();
}
