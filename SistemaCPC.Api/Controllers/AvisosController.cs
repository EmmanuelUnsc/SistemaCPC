using SistemaCPC.Api.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Dtos;
using SistemaCPC.Api.Models;

namespace SistemaCPC.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/avisos")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class AvisosController : ControllerBase
{
    private readonly CpcContext _context;

    public AvisosController(CpcContext context)
    {
        _context = context;
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpGet]
    [EndpointSummary("RF-22: todos los avisos, incluidos los vencidos (directorio)")]
    [ProducesResponseType<List<AvisoRespuesta>>(StatusCodes.Status200OK)]
    public Task<List<AvisoRespuesta>> Listar() => Respuestas(_context.Avisos);

    [HttpGet("vigentes")]
    [EndpointSummary("RF-22: avisos que vencen hoy o después (cualquier usuario con sesión)")]
    [ProducesResponseType<List<AvisoRespuesta>>(StatusCodes.Status200OK)]
    public Task<List<AvisoRespuesta>> ListarVigentes() => Respuestas(_context.Avisos.Where(a => a.FechaVencimiento >= Hoy));

    [Authorize(Roles = Roles.Directorio)]
    [HttpPost]
    [EndpointSummary("RF-22: publicar un aviso con su fecha de vencimiento")]
    [ProducesResponseType<AvisoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AvisoRespuesta>> Publicar(AvisoSolicitud solicitud)
    {
        if (solicitud.FechaVencimiento < Hoy)
        {
            return BadRequest(new ErrorRespuesta("La fecha de vencimiento no puede ser anterior a hoy.", nameof(solicitud.FechaVencimiento)));
        }

        var miembro = await _context.Usuarios.OfType<MiembroDirectorio>()
            .FirstAsync(u => u.Registro == User.Identity!.Name);

        var aviso = new Aviso
        {
            Titulo = solicitud.Titulo.Trim(), Mensaje = solicitud.Mensaje.Trim(), FechaPublicacion = Hoy,
            FechaVencimiento = solicitud.FechaVencimiento!.Value, MiembroDirectorioId = miembro.Id
        };
        _context.Avisos.Add(aviso);
        await _context.SaveChangesAsync();

        return Ok(new AvisoRespuesta(aviso.Id, aviso.Titulo, aviso.Mensaje, aviso.FechaPublicacion,
            aviso.FechaVencimiento, miembro.Nombre));
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpPut("{id:int}")]
    [EndpointSummary("RF-22: editar un aviso")]
    [ProducesResponseType<AvisoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AvisoRespuesta>> Editar(int id, AvisoSolicitud solicitud)
    {
        var aviso = await _context.Avisos.Include(a => a.MiembroDirectorio).FirstOrDefaultAsync(a => a.Id == id);

        if (aviso == null)
        {
            return NotFound(new ErrorRespuesta("No existe un aviso con ese identificador."));
        }

        if (solicitud.FechaVencimiento < Hoy)
        {
            return BadRequest(new ErrorRespuesta("La fecha de vencimiento no puede ser anterior a hoy.", nameof(solicitud.FechaVencimiento)));
        }

        aviso.Titulo = solicitud.Titulo.Trim();
        aviso.Mensaje = solicitud.Mensaje.Trim();
        aviso.FechaVencimiento = solicitud.FechaVencimiento!.Value;
        await _context.SaveChangesAsync();

        return Ok(new AvisoRespuesta(aviso.Id, aviso.Titulo, aviso.Mensaje, aviso.FechaPublicacion,
            aviso.FechaVencimiento, aviso.MiembroDirectorio!.Nombre));
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpDelete("{id:int}")]
    [EndpointSummary("RF-22: retirar un aviso")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Retirar(int id)
    {
        var aviso = await _context.Avisos.FindAsync(id);

        if (aviso == null)
        {
            return NotFound(new ErrorRespuesta("No existe un aviso con ese identificador."));
        }

        _context.Avisos.Remove(aviso);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);

    private static Task<List<AvisoRespuesta>> Respuestas(IQueryable<Aviso> avisos) =>
        avisos
            .OrderByDescending(a => a.FechaPublicacion)
            .ThenByDescending(a => a.Id)
            .Select(a => new AvisoRespuesta(a.Id, a.Titulo, a.Mensaje, a.FechaPublicacion, a.FechaVencimiento,
                a.MiembroDirectorio!.Nombre))
            .ToListAsync();
}
