using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class MiembroDirectorio : Usuario
{
    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(60)]
    public string Cargo { get; set; } = string.Empty;
}
