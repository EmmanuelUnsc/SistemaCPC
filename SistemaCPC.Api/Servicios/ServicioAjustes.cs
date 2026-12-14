using System.Globalization;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Models;

namespace SistemaCPC.Api.Servicios;

public interface IServicioAjustes
{
    Task<Ajuste> Registrar(Ajuste ajuste, Afiliado afiliado, string usuario);
}

public interface IServicioPagos
{
    Task<Pago> Corregir(Pago pago, Afiliado afiliado, int mesesCubiertos, string motivo, string usuario);
}

public class ServicioAjustes : IServicioAjustes
{
    private readonly CpcContext _context;

    public ServicioAjustes(CpcContext context)
    {
        _context = context;
    }

    public async Task<Ajuste> Registrar(Ajuste ajuste, Afiliado afiliado, string usuario)
    {
        ajuste.AfiliadoId = afiliado.Id;
        ajuste.Fecha = DateOnly.FromDateTime(DateTime.Today);
        afiliado.Ajustes.Add(ajuste);
        await _context.SaveChangesAsync();
        return ajuste;
    }
}

public class ServicioPagos : IServicioPagos
{
    private readonly CpcContext _context;

    public ServicioPagos(CpcContext context)
    {
        _context = context;
    }

    public async Task<Pago> Corregir(Pago pago, Afiliado afiliado, int mesesCubiertos, string motivo, string usuario)
    {
        if (mesesCubiertos < 1 || pago.MesesCubiertos < 1)
        {
            throw new ArgumentException("Los meses cubiertos deben ser al menos 1.");
        }

        pago.Monto = Math.Round(pago.Monto * mesesCubiertos / pago.MesesCubiertos, 2);
        pago.MesesCubiertos = mesesCubiertos;
        await _context.SaveChangesAsync();
        return pago;
    }
}

// Patrón Decorator
public class ServicioConBitacora : IServicioAjustes, IServicioPagos
{
    private readonly IServicioAjustes _ajustes;
    private readonly IServicioPagos _pagos;
    private readonly CpcContext _context;
    private readonly EstadoDeCuenta _estadoDeCuenta;

    public ServicioConBitacora(IServicioAjustes ajustes, IServicioPagos pagos, CpcContext context, EstadoDeCuenta estadoDeCuenta)
    {
        _ajustes = ajustes;
        _pagos = pagos;
        _context = context;
        _estadoDeCuenta = estadoDeCuenta;
    }

    public async Task<Ajuste> Registrar(
     Ajuste ajuste, Afiliado afiliado, string usuario)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        var deudaAnterior =
            _estadoDeCuenta.Resumir(afiliado).Deuda;

        var resultado = await _ajustes.Registrar(
            ajuste, afiliado, usuario);

        await RegistrarEnBitacora(
            usuario,
            $"Ajuste {ajuste.Tipo} ({afiliado.Registro}): {ajuste.Motivo}",
            deudaAnterior,
            _estadoDeCuenta.Resumir(afiliado).Deuda);

        await transaccion.CommitAsync();

        return resultado;
    }

    public async Task<Pago> Corregir(
    Pago pago,
    Afiliado afiliado,
    int mesesCubiertos,
    string motivo,
    string usuario)
    {
        await using var transaccion =
            await _context.Database.BeginTransactionAsync();

        var deudaAnterior =
            _estadoDeCuenta.Resumir(afiliado).Deuda;

        var antes = Recibo(pago.Monto, pago.MesesCubiertos);

        var resultado = await _pagos.Corregir(
            pago, afiliado, mesesCubiertos, motivo, usuario);

        await RegistrarEnBitacora(
            usuario,
            $"Corrección del pago {pago.NumeroRecibo} ({afiliado.Registro}): {antes} → {Recibo(pago.Monto, pago.MesesCubiertos)}. Motivo: {motivo}",
            deudaAnterior,
            _estadoDeCuenta.Resumir(afiliado).Deuda);

        await transaccion.CommitAsync();

        return resultado;
    }

    private static string Recibo(decimal monto, int meses) =>
        string.Create(CultureInfo.InvariantCulture, $"Bs {monto:0.##} / {meses} {(meses == 1 ? "mes" : "meses")}");

    private async Task RegistrarEnBitacora(string usuario, string motivo, decimal valorAnterior, decimal valorNuevo)
    {
        _context.Bitacora.Add(new RegistroBitacora
        {
            Fecha = DateTime.UtcNow,
            Usuario = usuario,
            Motivo = motivo,
            ValorAnterior = valorAnterior,
            ValorNuevo = valorNuevo
        });
        await _context.SaveChangesAsync();
    }
}
