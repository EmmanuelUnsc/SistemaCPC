namespace SistemaCPC.Web.Models;

public record AjusteDelHistorial(string Tipo, DateOnly Fecha, decimal Monto, string Motivo);
