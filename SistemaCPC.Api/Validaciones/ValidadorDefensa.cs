using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Configuracion;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Dtos;

namespace SistemaCPC.Api.Validaciones;

public record ErrorDefensa(string Mensaje, string Campo, bool EsConflicto = false);

// Patrón Chain of Responsibility
public abstract class ValidadorDefensa
{
    private ValidadorDefensa? _siguiente;

    public ValidadorDefensa Siguiente(ValidadorDefensa validador)
    {
        _siguiente = validador;
        return validador;
    }

    public async Task<ErrorDefensa?> Validar(SolicitudDefensa solicitud)
    {
        var error = await Revisar(solicitud);

        if (error != null || _siguiente == null)
        {
            return error;
        }

        return await _siguiente.Validar(solicitud);
    }

    protected abstract Task<ErrorDefensa?> Revisar(SolicitudDefensa solicitud);
}

public class ValidadorCatalogos : ValidadorDefensa
{
    private readonly CpcContext _context;

    public ValidadorCatalogos(CpcContext context)
    {
        _context = context;
    }

    protected override async Task<ErrorDefensa?> Revisar(SolicitudDefensa s)
    {
        if (!await _context.Universidades.AnyAsync(u => u.Id == s.UniversidadId))
        {
            return new ErrorDefensa("La universidad elegida no está en el catálogo.", nameof(s.UniversidadId));
        }

        if (s.CarreraId != null && !await _context.Carreras.AnyAsync(c => c.Id == s.CarreraId))
        {
            return new ErrorDefensa("La carrera elegida no está en el catálogo.", nameof(s.CarreraId));
        }

        if (s.ModalidadId != null && !await _context.Modalidades.AnyAsync(m => m.Id == s.ModalidadId))
        {
            return new ErrorDefensa("La modalidad elegida no está en el catálogo.", nameof(s.ModalidadId));
        }

        return null;
    }
}

public class ValidadorOficioUnico : ValidadorDefensa
{
    private readonly CpcContext _context;
    private readonly int? _defensaQueSeCorrige;

    public ValidadorOficioUnico(CpcContext context, int? defensaQueSeCorrige = null)
    {
        _context = context;
        _defensaQueSeCorrige = defensaQueSeCorrige;
    }

    protected override async Task<ErrorDefensa?> Revisar(SolicitudDefensa s)
    {
        var existe = await _context.Defensas.AnyAsync(d => d.NumeroOficio == s.NumeroOficio && d.Id != _defensaQueSeCorrige);
        return existe ? new ErrorDefensa("Ese número de oficio ya fue registrado.", nameof(s.NumeroOficio), EsConflicto: true) : null;
    }
}

public class ValidadorTribunalHabilitado : ValidadorDefensa
{
    private readonly CpcContext _context;

    public ValidadorTribunalHabilitado(CpcContext context)
    {
        _context = context;
    }

    protected override async Task<ErrorDefensa?> Revisar(SolicitudDefensa s)
    {
        var habilitado = await _context.Afiliados.AnyAsync(a =>
            a.Registro == s.RegistroTribunal && a.EsTribunal && a.FechaBaja == null);
        return habilitado ? null : new ErrorDefensa("El tribunal no existe o no está habilitado.", nameof(s.RegistroTribunal));
    }
}

public class AvisoTopeMensual
{
    private readonly CpcContext _context;
    private readonly ParametrosSistema _parametros;
    private readonly int? _defensaQueSeCorrige;

    public AvisoTopeMensual(CpcContext context, ParametrosSistema parametros, int? defensaQueSeCorrige = null)
    {
        _context = context;
        _parametros = parametros;
        _defensaQueSeCorrige = defensaQueSeCorrige;
    }

    public async Task<string?> Revisar(SolicitudDefensa s)
    {
        if (_parametros.TopeDefensasMes == 0)
        {
            return null;
        }

        var fecha = s.Fecha!.Value;
        var delMes = await _context.Defensas.CountAsync(d =>
            d.Afiliado!.Registro == s.RegistroTribunal && d.Id != _defensaQueSeCorrige &&
            d.Fecha.Year == fecha.Year && d.Fecha.Month == fecha.Month);

        return delMes >= _parametros.TopeDefensasMes
            ? $"El tribunal ya tenía {delMes} {(delMes == 1 ? "defensa" : "defensas")} en {fecha:MM/yyyy} y el tope es {_parametros.TopeDefensasMes}: se registró igual, revise si conviene nominar a otro."
            : null;
    }
}
