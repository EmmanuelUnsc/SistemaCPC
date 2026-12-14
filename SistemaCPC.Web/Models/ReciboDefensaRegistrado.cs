namespace SistemaCPC.Web.Models;

public record ReciboDefensaRegistrado(int DefensaId, string NumeroOficio, string NumeroRecibo, DateOnly Fecha,
    decimal Monto, string Tribunal, decimal SaldoAnterior, decimal SaldoNuevo);
