namespace SistemaCPC.Web.Models;

public record PagoRegistrado(string NumeroRecibo, DateOnly Fecha, decimal Monto, int MesesCubiertos, string Origen,
    string? Detalle, string? Universidad);
