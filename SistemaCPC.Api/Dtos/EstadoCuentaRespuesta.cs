namespace SistemaCPC.Api.Dtos;

public record EstadoCuentaRespuesta(string Registro, string Nombre, string Estado, int MesesAdeudados,
    decimal Deuda, decimal AporteMensual, List<AnioAdeudado> MesesPorAnio, List<PagoDelHistorial> Pagos,
    List<AjusteDelHistorial> Ajustes);
