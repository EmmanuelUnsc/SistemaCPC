namespace SistemaCPC.Api.Dtos;

public record AjusteRespuesta(string Tipo, decimal Monto, string Motivo, DateOnly Fecha);
