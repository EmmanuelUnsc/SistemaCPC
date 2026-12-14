namespace SistemaCPC.Api.Dtos;

public record SaldoTribunalRespuesta(string Registro, string Nombre, int DefensasPorPagar, decimal MontoPorCobrar,
    decimal DeudaAportes, decimal SaldoNeto, List<DefensaDelTribunal> Defensas);
