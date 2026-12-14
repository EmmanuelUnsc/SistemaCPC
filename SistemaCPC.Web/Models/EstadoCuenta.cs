namespace SistemaCPC.Web.Models;

public record EstadoCuenta(string Registro, string Nombre, string Estado, int MesesAdeudados, decimal Deuda,
    decimal AporteMensual, List<AnioAdeudado> MesesPorAnio, List<PagoDelHistorial> Pagos, List<AjusteDelHistorial> Ajustes);
