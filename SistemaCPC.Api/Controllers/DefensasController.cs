using SistemaCPC.Api.Seguridad;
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

[Authorize(Roles = Roles.Directorio)]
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
        var defensas = await ConTribunalYRecibo()
            .OrderByDescending(d => d.Fecha)
            .ThenByDescending(d => d.Id)
            .ToListAsync();
        return defensas.Select(Respuesta).ToList();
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
    [EndpointSummary("CU-07: registrar una defensa (la valida una cadena: catálogos, oficio único y tribunal habilitado; 409 si el oficio se repite; avisa si el tribunal está inactivo, tiene deuda u observación, RF-26, o llegó al tope del mes, RF-34)")]
    [ProducesResponseType<DefensaGuardadaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DefensaGuardadaRespuesta>> Registrar(SolicitudDefensa solicitud)
    {
        solicitud.NumeroOficio = solicitud.NumeroOficio.Trim();
        var error = await Validar(solicitud, null);

        if (error != null)
        {
            var respuesta = new ErrorRespuesta(error.Mensaje, error.Campo);
            return error.EsConflicto ? Conflict(respuesta) : BadRequest(respuesta);
        }

        var tribunal = await TribunalConCuenta(solicitud.RegistroTribunal);
        var advertencias = await Advertencias(solicitud, tribunal, null);
        var defensa = new Defensa { AfiliadoId = tribunal.Id, Estado = EstadoDefensa.PorPagar };
        CopiarDatos(defensa, solicitud);
        _context.Defensas.Add(defensa);
        await _context.SaveChangesAsync();

        return Ok(await RespuestaGuardada(defensa.Id, advertencias));
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("CU-07, RF-08: corregir una defensa (misma cadena que el alta, 409 si el oficio se repite; si ya está pagada no se cambia el tribunal)")]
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
            return Conflict(new ErrorRespuesta("La defensa ya está pagada: no se puede cambiar el tribunal.", nameof(solicitud.RegistroTribunal)));
        }

        solicitud.NumeroOficio = solicitud.NumeroOficio.Trim();
        var error = await Validar(solicitud, id);

        if (error != null)
        {
            var respuesta = new ErrorRespuesta(error.Mensaje, error.Campo);
            return error.EsConflicto ? Conflict(respuesta) : BadRequest(respuesta);
        }

        var tribunal = await TribunalConCuenta(solicitud.RegistroTribunal);
        var advertencias = await Advertencias(solicitud, tribunal, id);
        CopiarDatos(defensa, solicitud);
        defensa.Afiliado = tribunal;
        await _context.SaveChangesAsync();

        return Ok(await RespuestaGuardada(defensa.Id, advertencias));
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
            return BadRequest(new ErrorRespuesta("La fecha del recibo no puede ser posterior a hoy.", nameof(solicitud.Fecha)));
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

    private Task<ErrorDefensa?> Validar(SolicitudDefensa solicitud, int? defensaQueSeCorrige)
    {
        var cadena = new ValidadorCatalogos(_context);
        cadena.Siguiente(new ValidadorOficioUnico(_context, defensaQueSeCorrige))
              .Siguiente(new ValidadorTribunalHabilitado(_context));

        return cadena.Validar(solicitud);
    }

    private IQueryable<Defensa> ConTribunalYRecibo() =>
        _context.Defensas
            .Include(d => d.Afiliado)
            .Include(d => d.Recibo)
            .Include(d => d.Universidad)
            .Include(d => d.Carrera)
            .Include(d => d.Modalidad);

    private Task<Afiliado> TribunalConCuenta(string registro) =>
        _context.Afiliados.Include(a => a.Pagos).Include(a => a.Ajustes).FirstAsync(a => a.Registro == registro);

    private async Task<List<string>> Advertencias(SolicitudDefensa solicitud, Afiliado tribunal, int? defensaQueSeCorrige)
    {
        var advertencias = new List<string>();
        var resumen = _estadoDeCuenta.Resumir(tribunal);

        if (resumen.Estado == EstadoAfiliado.Inactivo)
        {
            advertencias.Add($"El tribunal tiene una deuda de Bs {resumen.Deuda:0.##} ({resumen.MesesAdeudados} meses): está inactivo y no es nominable.");
        }
        else if (resumen.Deuda > 0)
        {
            advertencias.Add($"El tribunal tiene una deuda de Bs {resumen.Deuda:0.##} ({resumen.MesesAdeudados} {(resumen.MesesAdeudados == 1 ? "mes" : "meses")}).");
        }

        if (!string.IsNullOrWhiteSpace(tribunal.ObservacionTribunal))
        {
            advertencias.Add($"Observación del tribunal: {tribunal.ObservacionTribunal.Trim()}");
        }

        var tope = await new AvisoTopeMensual(_context, _parametros, defensaQueSeCorrige).Revisar(solicitud);

        if (tope != null)
        {
            advertencias.Add(tope);
        }

        return advertencias;
    }

    private static void CopiarDatos(Defensa defensa, SolicitudDefensa s)
    {
        defensa.NumeroOficio = s.NumeroOficio;
        defensa.UniversidadId = s.UniversidadId!.Value;
        defensa.Carta = (s.Carta ?? string.Empty).Trim();
        defensa.Fecha = s.Fecha!.Value;
        defensa.OficioUniversidad = Limpiar(s.OficioUniversidad);
        defensa.FechaRecepcion = s.FechaRecepcion;
        defensa.Estudiante = Limpiar(s.Estudiante);
        defensa.CarreraId = s.CarreraId;
        defensa.ModalidadId = s.ModalidadId;
        defensa.Hora = s.Hora;
        defensa.Direccion = Limpiar(s.Direccion);
        defensa.Aula = Limpiar(s.Aula);
    }

    private static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static DefensaRespuesta Respuesta(Defensa d) =>
        new(d.Id, d.NumeroOficio, d.UniversidadId, d.Universidad!.Nombre, d.Carta, d.Fecha, d.Afiliado!.Registro,
            d.Afiliado.Registro + " - " + d.Afiliado.Nombre, d.Estado.ToString(), d.Recibo?.NumeroRecibo,
            d.OficioUniversidad, d.FechaRecepcion, d.Estudiante, d.CarreraId, d.Carrera?.Nombre, d.ModalidadId,
            d.Modalidad?.Nombre, d.Hora, d.Direccion, d.Aula);

    private async Task<DefensaGuardadaRespuesta> RespuestaGuardada(int id, List<string> advertencias)
    {
        var guardada = await ConTribunalYRecibo().AsNoTracking().FirstAsync(d => d.Id == id);
        return new DefensaGuardadaRespuesta(Respuesta(guardada), advertencias);
    }
}
