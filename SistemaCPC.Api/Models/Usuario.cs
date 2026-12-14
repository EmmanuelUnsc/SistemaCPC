using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public abstract class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Registro { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string ContrasenaCifrada { get; set; } = string.Empty;

    public Rol Rol { get; set; }

    public bool DebeCambiarContrasena { get; set; } = false;
}
