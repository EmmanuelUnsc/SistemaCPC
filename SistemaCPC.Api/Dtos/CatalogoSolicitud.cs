using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class CatalogoSolicitud
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre tiene como máximo 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;
}
