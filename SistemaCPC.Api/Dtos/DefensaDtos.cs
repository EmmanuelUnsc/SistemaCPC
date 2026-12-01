using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class PagoDefensaSolicitud
{
    [Required(ErrorMessage = "El número de recibo es obligatorio.")]
    [StringLength(20, ErrorMessage = "El número de recibo tiene como máximo 20 caracteres.")]
    public string NumeroRecibo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del recibo es obligatoria.")]
    public DateOnly? Fecha { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El monto debe ser mayor a 0.")]
    public decimal? Monto { get; set; }
}

public record ReciboDefensaRespuesta(int DefensaId, string NumeroOficio, string NumeroRecibo, DateOnly Fecha,
    decimal Monto, string Tribunal, decimal SaldoAnterior, decimal SaldoNuevo);
