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
[Route("api/catalogos")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class CatalogosController : ControllerBase
{
    private readonly CpcContext _context;

    public CatalogosController(CpcContext context)
    {
        _context = context;
    }

    [HttpGet("universidades")]
    [EndpointSummary("RF-27: universidades del catálogo, por nombre (cualquier usuario con sesión)")]
    [ProducesResponseType<List<UniversidadRespuesta>>(StatusCodes.Status200OK)]
    public async Task<List<UniversidadRespuesta>> ListarUniversidades()
    {
        return await _context.Universidades
            .OrderBy(u => u.Nombre)
            .Select(u => new UniversidadRespuesta(u.Id, u.Nombre, u.Direccion, u.Autoridad, u.Cargo, u.Defensas.Count))
            .ToListAsync();
    }

    [HttpGet("universidades/{id:int}")]
    [EndpointSummary("RF-27: una universidad del catálogo")]
    [ProducesResponseType<UniversidadRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UniversidadRespuesta>> ObtenerUniversidad(int id)
    {
        var universidad = await _context.Universidades
            .Where(u => u.Id == id)
            .Select(u => new UniversidadRespuesta(u.Id, u.Nombre, u.Direccion, u.Autoridad, u.Cargo, u.Defensas.Count))
            .FirstOrDefaultAsync();

        if (universidad == null)
        {
            return NotFound(new ErrorRespuesta("No existe una universidad con ese identificador."));
        }

        return universidad;
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpPost("universidades")]
    [EndpointSummary("RF-27: agregar una universidad con su dirección, autoridad y cargo")]
    [ProducesResponseType<UniversidadRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UniversidadRespuesta>> CrearUniversidad(UniversidadSolicitud solicitud)
    {
        var nombre = solicitud.Nombre.Trim();

        if (await NombreRepetido(_context.Universidades, nombre, null))
        {
            return Conflict(new ErrorRespuesta("Ya existe una universidad con ese nombre.", nameof(solicitud.Nombre)));
        }

        var universidad = new Universidad { Nombre = nombre };
        CopiarDatos(universidad, solicitud);
        _context.Universidades.Add(universidad);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerUniversidad), new { id = universidad.Id }, RespuestaUniversidad(universidad, 0));
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpPut("universidades/{id:int}")]
    [EndpointSummary("RF-27: corregir una universidad (las defensas que la usan muestran el nombre nuevo)")]
    [ProducesResponseType<UniversidadRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UniversidadRespuesta>> ActualizarUniversidad(int id, UniversidadSolicitud solicitud)
    {
        var universidad = await _context.Universidades.FindAsync(id);

        if (universidad == null)
        {
            return NotFound(new ErrorRespuesta("No existe una universidad con ese identificador."));
        }

        var nombre = solicitud.Nombre.Trim();

        if (await NombreRepetido(_context.Universidades, nombre, id))
        {
            return Conflict(new ErrorRespuesta("Ya existe una universidad con ese nombre.", nameof(solicitud.Nombre)));
        }

        universidad.Nombre = nombre;
        CopiarDatos(universidad, solicitud);
        await _context.SaveChangesAsync();

        return RespuestaUniversidad(universidad, await _context.Defensas.CountAsync(d => d.UniversidadId == id));
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpDelete("universidades/{id:int}")]
    [EndpointSummary("RF-27: quitar una universidad del catálogo (solo si ninguna defensa la usa)")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> EliminarUniversidad(int id) =>
        Eliminar(_context.Universidades, id, () => _context.Defensas.AnyAsync(d => d.UniversidadId == id), "una universidad", "La universidad");

    [HttpGet("carreras")]
    [EndpointSummary("RF-27: carreras del catálogo, por nombre (cualquier usuario con sesión)")]
    [ProducesResponseType<List<CatalogoRespuesta>>(StatusCodes.Status200OK)]
    public Task<List<CatalogoRespuesta>> ListarCarreras() =>
        _context.Carreras.OrderBy(c => c.Nombre).Select(c => new CatalogoRespuesta(c.Id, c.Nombre, c.Defensas.Count)).ToListAsync();

    [HttpGet("carreras/{id:int}")]
    [EndpointSummary("RF-27: una carrera del catálogo")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogoRespuesta>> ObtenerCarrera(int id)
    {
        var carrera = await _context.Carreras.Where(c => c.Id == id)
            .Select(c => new CatalogoRespuesta(c.Id, c.Nombre, c.Defensas.Count)).FirstOrDefaultAsync();
        return carrera == null ? NotFound(new ErrorRespuesta("No existe una carrera con ese identificador.")) : carrera;
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpPost("carreras")]
    [EndpointSummary("RF-27: agregar una carrera")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<ActionResult<CatalogoRespuesta>> CrearCarrera(CatalogoSolicitud solicitud) =>
        Crear(_context.Carreras, new Carrera { Nombre = solicitud.Nombre.Trim() }, nameof(ObtenerCarrera), "una carrera");

    [Authorize(Roles = Roles.Directorio)]
    [HttpPut("carreras/{id:int}")]
    [EndpointSummary("RF-27: corregir el nombre de una carrera")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<ActionResult<CatalogoRespuesta>> ActualizarCarrera(int id, CatalogoSolicitud solicitud) =>
        Actualizar(_context.Carreras, id, solicitud.Nombre.Trim(), () => _context.Defensas.CountAsync(d => d.CarreraId == id), "una carrera");

    [Authorize(Roles = Roles.Directorio)]
    [HttpDelete("carreras/{id:int}")]
    [EndpointSummary("RF-27: quitar una carrera del catálogo (solo si ninguna defensa la usa)")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> EliminarCarrera(int id) =>
        Eliminar(_context.Carreras, id, () => _context.Defensas.AnyAsync(d => d.CarreraId == id), "una carrera", "La carrera");

    [HttpGet("modalidades")]
    [EndpointSummary("RF-27: modalidades de graduación del catálogo, por nombre (cualquier usuario con sesión)")]
    [ProducesResponseType<List<CatalogoRespuesta>>(StatusCodes.Status200OK)]
    public Task<List<CatalogoRespuesta>> ListarModalidades() =>
        _context.Modalidades.OrderBy(m => m.Nombre).Select(m => new CatalogoRespuesta(m.Id, m.Nombre, m.Defensas.Count)).ToListAsync();

    [HttpGet("modalidades/{id:int}")]
    [EndpointSummary("RF-27: una modalidad de graduación del catálogo")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CatalogoRespuesta>> ObtenerModalidad(int id)
    {
        var modalidad = await _context.Modalidades.Where(m => m.Id == id)
            .Select(m => new CatalogoRespuesta(m.Id, m.Nombre, m.Defensas.Count)).FirstOrDefaultAsync();
        return modalidad == null ? NotFound(new ErrorRespuesta("No existe una modalidad con ese identificador.")) : modalidad;
    }

    [Authorize(Roles = Roles.Directorio)]
    [HttpPost("modalidades")]
    [EndpointSummary("RF-27: agregar una modalidad de graduación")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<ActionResult<CatalogoRespuesta>> CrearModalidad(CatalogoSolicitud solicitud) =>
        Crear(_context.Modalidades, new Modalidad { Nombre = solicitud.Nombre.Trim() }, nameof(ObtenerModalidad), "una modalidad");

    [Authorize(Roles = Roles.Directorio)]
    [HttpPut("modalidades/{id:int}")]
    [EndpointSummary("RF-27: corregir el nombre de una modalidad de graduación")]
    [ProducesResponseType<CatalogoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<ActionResult<CatalogoRespuesta>> ActualizarModalidad(int id, CatalogoSolicitud solicitud) =>
        Actualizar(_context.Modalidades, id, solicitud.Nombre.Trim(), () => _context.Defensas.CountAsync(d => d.ModalidadId == id), "una modalidad");

    [Authorize(Roles = Roles.Directorio)]
    [HttpDelete("modalidades/{id:int}")]
    [EndpointSummary("RF-27: quitar una modalidad del catálogo (solo si ninguna defensa la usa)")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> EliminarModalidad(int id) =>
        Eliminar(_context.Modalidades, id, () => _context.Defensas.AnyAsync(d => d.ModalidadId == id), "una modalidad", "La modalidad");

    private static Task<bool> NombreRepetido<T>(DbSet<T> elementos, string nombre, int? id) where T : class, IElementoCatalogo =>
        elementos.AnyAsync(e => e.Nombre == nombre && e.Id != id);

    private async Task<ActionResult<CatalogoRespuesta>> Crear<T>(DbSet<T> elementos, T elemento, string obtener, string cual)
        where T : class, IElementoCatalogo
    {
        if (await NombreRepetido(elementos, elemento.Nombre, null))
        {
            return Conflict(new ErrorRespuesta($"Ya existe {cual} con ese nombre.", nameof(CatalogoSolicitud.Nombre)));
        }

        elementos.Add(elemento);
        await _context.SaveChangesAsync();

        return CreatedAtAction(obtener, new { id = elemento.Id }, new CatalogoRespuesta(elemento.Id, elemento.Nombre, 0));
    }

    private async Task<ActionResult<CatalogoRespuesta>> Actualizar<T>(DbSet<T> elementos, int id, string nombre,
        Func<Task<int>> contarDefensas, string cual) where T : class, IElementoCatalogo
    {
        var elemento = await elementos.FindAsync(id);

        if (elemento == null)
        {
            return NotFound(new ErrorRespuesta($"No existe {cual} con ese identificador."));
        }

        if (await NombreRepetido(elementos, nombre, id))
        {
            return Conflict(new ErrorRespuesta($"Ya existe {cual} con ese nombre.", nameof(CatalogoSolicitud.Nombre)));
        }

        elemento.Nombre = nombre;
        await _context.SaveChangesAsync();

        return new CatalogoRespuesta(elemento.Id, elemento.Nombre, await contarDefensas());
    }

    private async Task<IActionResult> Eliminar<T>(DbSet<T> elementos, int id, Func<Task<bool>> estaEnUso, string cual, string nombreDelElemento)
        where T : class, IElementoCatalogo
    {
        var elemento = await elementos.FindAsync(id);

        if (elemento == null)
        {
            return NotFound(new ErrorRespuesta($"No existe {cual} con ese identificador."));
        }

        if (await estaEnUso())
        {
            return Conflict(new ErrorRespuesta($"{nombreDelElemento} «{elemento.Nombre}» está en uso en defensas registradas: no se puede quitar."));
        }

        elementos.Remove(elemento);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static void CopiarDatos(Universidad universidad, UniversidadSolicitud solicitud)
    {
        universidad.Direccion = Limpiar(solicitud.Direccion);
        universidad.Autoridad = Limpiar(solicitud.Autoridad);
        universidad.Cargo = Limpiar(solicitud.Cargo);
    }

    private static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static UniversidadRespuesta RespuestaUniversidad(Universidad u, int defensas) =>
        new(u.Id, u.Nombre, u.Direccion, u.Autoridad, u.Cargo, defensas);
}
