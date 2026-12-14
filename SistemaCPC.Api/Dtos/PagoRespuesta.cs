namespace SistemaCPC.Api.Dtos;

public record PagoRespuesta(string NumeroRecibo, DateOnly Fecha, decimal Monto, int MesesCubiertos, string Origen,
    string? Detalle, string? Universidad);
