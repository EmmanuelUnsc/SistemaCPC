namespace SistemaCPC.Api.Dtos;

public record AjusteDelHistorial(string Tipo, DateOnly Fecha, decimal Monto, string Motivo);
