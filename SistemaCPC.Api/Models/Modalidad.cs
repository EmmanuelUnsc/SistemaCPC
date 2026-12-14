using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class Modalidad : IElementoCatalogo
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public List<Defensa> Defensas { get; set; } = new();
}
