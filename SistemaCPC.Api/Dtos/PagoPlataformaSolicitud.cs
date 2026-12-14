using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class PagoPlataformaSolicitud
{
    [Range(1, 120, ErrorMessage = "Los meses cubiertos van de 1 a 120.")]
    public int MesesCubiertos { get; set; }
}
