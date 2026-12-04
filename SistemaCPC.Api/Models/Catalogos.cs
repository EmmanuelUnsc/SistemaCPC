using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public interface IElementoCatalogo
{
    int Id { get; }
    string Nombre { get; set; }
}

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

public class Carrera : IElementoCatalogo
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public List<Defensa> Defensas { get; set; } = new();
}

public class Modalidad : IElementoCatalogo
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public List<Defensa> Defensas { get; set; } = new();
}
