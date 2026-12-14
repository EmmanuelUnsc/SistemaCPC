using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class LoginSolicitud
{
    [Required(ErrorMessage = "El registro es obligatorio.")]
    public string Registro { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Contrasena { get; set; } = string.Empty;
}
