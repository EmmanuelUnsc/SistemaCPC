namespace SistemaCPC.Web.Models;

public record RegistroBitacora(DateTime Fecha, string Usuario, string Motivo, decimal ValorAnterior, decimal ValorNuevo);
