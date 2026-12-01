using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class ReciboDefensa
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string NumeroRecibo { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }

    public decimal Monto { get; set; }

    public int DefensaId { get; set; }
    public Defensa? Defensa { get; set; }
}
