namespace SistemaCPC.Api.Dtos;

public record ReciboDefensaRespuesta(int DefensaId, string NumeroOficio, string NumeroRecibo, DateOnly Fecha,
    decimal Monto, string Tribunal, decimal SaldoAnterior, decimal SaldoNuevo);
