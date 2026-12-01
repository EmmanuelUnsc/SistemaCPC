using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Configuracion;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Dtos;
using SistemaCPC.Api.Models;
using SistemaCPC.Api.Servicios;
using SistemaCPC.Api.Validaciones;

namespace SistemaCPC.Api.Controllers;

[Authorize(Roles = "Directorio")]
[ApiController]
[Route("api/defensas")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class DefensasController : ControllerBase
{
    private readonly CpcContext _context;
    private readonly ParametrosSistema _parametros;
    private readonly EstadoDeCuenta _estadoDeCuenta;
    private readonly ServicioBitacora _bitacora;

    public DefensasController(CpcContext context, ParametrosSistema parametros, EstadoDeCuenta estadoDeCuenta,
        ServicioBitacora bitacora)
    {
        _context = context;
        _parametros = parametros;
        _estadoDeCuenta = estadoDeCuenta;
        _bitacora = bitacora;
    }

    [HttpGet]
    [EndpointSummary("CU-07: defensas registradas, de la más reciente a la más antigua")]
    [ProducesResponseType<List<DefensaRespuesta>>(StatusCodes.Status200OK)]
    public async Task<List<DefensaRespuesta>> Listar()
    {
        return await _context.Defensas
            .OrderByDescending(d => d.Fecha)
            .ThenByDescending(d => d.Id)
            .Select(d => new DefensaRespuesta(d.Id, d.NumeroOficio, d.Universidad, d.Carta, d.Fecha,
                d.Afiliado!.Registro, d.Afiliado.Registro + " - " + d.Afiliado.Nombre, d.Estado.ToString(),
                d.Recibo != null ? d.Recibo.NumeroRecibo : null))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("CU-07: una defensa por su identificador")]
    [ProducesResponseType<DefensaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DefensaRespuesta>> Obtener(int id)
    {
        var defensa = await ConTribunalYRecibo().FirstOrDefaultAsync(d => d.Id == id);

        if (defensa == null)
        {
            return NotFound(new ErrorRespuesta("No existe una defensa con ese identificador."));
        }

        return Respuesta(defensa);
    }

    [HttpPost]
    [EndpointSummary("CU-07: registrar una defensa (la valida una cadena: datos completos, oficio único, tribunal habilitado y tope mensual; RF-26 avisa si el tribunal está inactivo)")]
    [ProducesResponseType<DefensaGuardadaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DefensaGuardadaRespuesta>> Registrar(SolicitudDefensa solicitud)
    {
        var error = await Validar(solicitud, null);

        if (error != null)
        {
            return BadRequest(new ErrorRespuesta(error));
        }

        var tribunal = await TribunalConCuenta(solicitud.RegistroTribunal);
        var defensa = new Defensa
        {
            NumeroOficio = solicitud.NumeroOficio, Universidad = solicitud.Universidad, Carta = solicitud.Carta,
            Fecha = solicitud.Fecha, AfiliadoId = tribunal.Id, Estado = EstadoDefensa.PorPagar
        };
        _context.Defensas.Add(defensa);
        await _context.SaveChangesAsync();

        return Ok(RespuestaGuardada(defensa, tribunal));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("CU-07, RF-08: corregir una defensa (misma cadena que el alta; si ya está pagada no se cambia el tribunal)")]
    [ProducesResponseType<DefensaGuardadaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DefensaGuardadaRespuesta>> Corregir(int id, SolicitudDefensa solicitud)
    {
        var defensa = await ConTribunalYRecibo().FirstOrDefaultAsync(d => d.Id == id);

        if (defensa == null)
        {
            return NotFound(new ErrorRespuesta("No existe una defensa con ese identificador."));
        }

        if (defensa.Estado == EstadoDefensa.Pagada && defensa.Afiliado!.Registro != solicitud.RegistroTribunal)
        {
            return Conflict(new ErrorRespuesta("La defensa ya está pagada: no se puede cambiar el tribunal."));
        }

        var error = await Validar(solicitud, id);

        if (error != null)
        {
            return BadRequest(new ErrorRespuesta(error));
        }

        var tribunal = await TribunalConCuenta(solicitud.RegistroTribunal);
        defensa.NumeroOficio = solicitud.NumeroOficio;
        defensa.Universidad = solicitud.Universidad;
        defensa.Carta = solicitud.Carta;
        defensa.Fecha = solicitud.Fecha;
        defensa.Afiliado = tribunal;
        await _context.SaveChangesAsync();

        return Ok(RespuestaGuardada(defensa, tribunal));
    }

    [HttpPost("{id:int}/pago")]
    [EndpointSummary("CU-07, RF-10: pagar una defensa con un recibo; pasa a Pagada y el cambio de saldo del tribunal queda en la bitácora")]
    [ProducesResponseType<ReciboDefensaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReciboDefensaRespuesta>> Pagar(int id, PagoDefensaSolicitud solicitud)
    {
        var defensa = await ConTribunalYRecibo().FirstOrDefaultAsync(d => d.Id == id);

        if (defensa == null)
        {
            return NotFound(new ErrorRespuesta("No existe una defensa con ese identificador."));
        }

        if (defensa.Estado == EstadoDefensa.Pagada)
        {
            return Conflict(new ErrorRespuesta("La defensa ya está pagada."));
        }

        if (solicitud.Fecha > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new ErrorRespuesta("La fecha del recibo no puede ser posterior a hoy."));
        }

        var tribunal = defensa.Afiliado!;
        var porPagar = await _context.Defensas.CountAsync(d => d.AfiliadoId == tribunal.Id && d.Estado == EstadoDefensa.PorPagar);
        var saldoAnterior = porPagar * _parametros.MontoPorDefensa;
        var saldoNuevo = (porPagar - 1) * _parametros.MontoPorDefensa;

        var recibo = new ReciboDefensa
        {
            NumeroRecibo = solicitud.NumeroRecibo.Trim(), Fecha = solicitud.Fecha!.Value,
            Monto = solicitud.Monto ?? _parametros.MontoPorDefensa, DefensaId = defensa.Id
        };
        _context.RecibosDefensas.Add(recibo);
        defensa.Estado = EstadoDefensa.Pagada;
        _bitacora.Anotar(User.Identity!.Name!,
            $"Pago de la defensa {defensa.NumeroOficio} ({tribunal.Registro}), recibo {recibo.NumeroRecibo}: saldo de defensas del tribunal",
            saldoAnterior, saldoNuevo);
        await _context.SaveChangesAsync();

        return Ok(new ReciboDefensaRespuesta(defensa.Id, defensa.NumeroOficio, recibo.NumeroRecibo, recibo.Fecha,
            recibo.Monto, tribunal.Registro + " - " + tribunal.Nombre, saldoAnterior, saldoNuevo));
    }

    private Task<string?> Validar(SolicitudDefensa solicitud, int? defensaQueSeCorrige)
    {
        var cadena = new ValidadorDatosCompletos();
        cadena.Siguiente(new ValidadorOficioUnico(_context, defensaQueSeCorrige))
              .Siguiente(new ValidadorTribunalHabilitado(_context))
              .Siguiente(new ValidadorTopeMensual(_context, _parametros, defensaQueSeCorrige));

        return cadena.Validar(solicitud);
    }

    private IQueryable<Defensa> ConTribunalYRecibo() =>
        _context.Defensas.Include(d => d.Afiliado).Include(d => d.Recibo);

    private Task<Afiliado> TribunalConCuenta(string registro) =>
        _context.Afiliados.Include(a => a.Pagos).Include(a => a.Ajustes).FirstAsync(a => a.Registro == registro);

    private List<string> Advertencias(Afiliado tribunal)
    {
        var resumen = _estadoDeCuenta.Resumir(tribunal);

        if (resumen.Estado != EstadoAfiliado.Inactivo)
        {
            return new();
        }

        return new()
        {
            $"El tribunal tiene una deuda de Bs {resumen.Deuda:0.##} ({resumen.MesesAdeudados} meses): está inactivo y no es nominable."
        };
    }

    private static DefensaRespuesta Respuesta(Defensa d) =>
        new(d.Id, d.NumeroOficio, d.Universidad, d.Carta, d.Fecha, d.Afiliado!.Registro,
            d.Afiliado.Registro + " - " + d.Afiliado.Nombre, d.Estado.ToString(), d.Recibo?.NumeroRecibo);

    private DefensaGuardadaRespuesta RespuestaGuardada(Defensa d, Afiliado tribunal) =>
        new(d.Id, d.NumeroOficio, d.Universidad, d.Carta, d.Fecha, tribunal.Registro,
            tribunal.Registro + " - " + tribunal.Nombre, d.Estado.ToString(), d.Recibo?.NumeroRecibo,
            Advertencias(tribunal));
}
