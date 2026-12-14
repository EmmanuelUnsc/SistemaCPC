using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class RegistroBitacora
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; }

    [StringLength(20)]
    public string Usuario { get; set; } = string.Empty;

    [StringLength(300)]
    public string Motivo { get; set; } = string.Empty;

    public decimal ValorAnterior { get; set; }

    public decimal ValorNuevo { get; set; }
}
