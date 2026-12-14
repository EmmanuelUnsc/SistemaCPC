using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Dtos;
using SistemaCPC.Api.Models;
using SistemaCPC.Api.Seguridad;

namespace SistemaCPC.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly CpcContext _context;
    private readonly EmisorToken _emisor;
    private readonly IntentosDeIngreso _intentos;

    public AuthController(CpcContext context, EmisorToken emisor, IntentosDeIngreso intentos)
    {
        _context = context;
        _emisor = emisor;
        _intentos = intentos;
    }

    [HttpPost("login")]
    [EndpointSummary("CU-01: iniciar sesión y obtener el token (dura 15 minutos)")]
    [ProducesResponseType<LoginRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginRespuesta>> Login(LoginSolicitud solicitud)
    {
        if (_intentos.EstaBloqueado(solicitud.Registro))
        {
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new ErrorRespuesta("Demasiados intentos. Espere un minuto y vuelva a intentar."));
        }

        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Registro == solicitud.Registro);

        if (usuario == null)
        {
            _intentos.RegistrarFallo(solicitud.Registro);
            return Unauthorized(new ErrorRespuesta("Registro o contraseña incorrectos."));
        }

        var resultado = new PasswordHasher<Usuario>()
            .VerifyHashedPassword(usuario, usuario.ContrasenaCifrada, solicitud.Contrasena);

        if (resultado == PasswordVerificationResult.Failed)
        {
            _intentos.RegistrarFallo(solicitud.Registro);
            return Unauthorized(new ErrorRespuesta("Registro o contraseña incorrectos."));
        }

        _intentos.Limpiar(solicitud.Registro);
        return Ok(Respuesta(usuario));
    }

    [Authorize]
    [HttpPost("renovar")]
    [EndpointSummary("Renovar el token antes de que venza")]
    [ProducesResponseType<LoginRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginRespuesta>> Renovar()
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Registro == User.Identity!.Name);

        if (usuario == null)
        {
            return Unauthorized(new ErrorRespuesta("El usuario ya no existe."));
        }

        return Ok(Respuesta(usuario));
    }

    [Authorize]
    [HttpPut("contrasena")]
    [EndpointSummary("CU-01: cambiar la contraseña del usuario que inició sesión")]
    [ProducesResponseType<MensajeRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorRespuesta>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MensajeRespuesta>> CambiarContrasena(CambioContrasenaSolicitud solicitud)
    {
        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Registro == User.Identity!.Name);

        if (usuario == null)
        {
            return Unauthorized(new ErrorRespuesta("El usuario ya no existe."));
        }

        var hasher = new PasswordHasher<Usuario>();

        if (hasher.VerifyHashedPassword(usuario, usuario.ContrasenaCifrada, solicitud.ContrasenaActual)
            == PasswordVerificationResult.Failed)
        {
            return BadRequest(new ErrorRespuesta("La contraseña actual no es correcta.", nameof(solicitud.ContrasenaActual)));
        }

        if (solicitud.ContrasenaNueva == solicitud.ContrasenaActual)
        {
            return BadRequest(new ErrorRespuesta("La contraseña nueva debe ser distinta de la actual.", nameof(solicitud.ContrasenaNueva)));
        }

        usuario.ContrasenaCifrada = hasher.HashPassword(usuario, solicitud.ContrasenaNueva);
        usuario.DebeCambiarContrasena = false;
        await _context.SaveChangesAsync();

        return Ok(new MensajeRespuesta("La contraseña se cambió correctamente."));
    }

    private LoginRespuesta Respuesta(Usuario usuario)
    {
        var token = _emisor.Emitir(usuario);

        return new LoginRespuesta
        {
            Id = usuario.Id,
            Registro = usuario.Registro,

            Nombre = usuario switch
            {
                Afiliado a => a.Nombre,
                MiembroDirectorio m => m.Nombre,
                _ => usuario.Registro
            },

            Rol = usuario.Rol.ToString(),
            EsTribunal = usuario is Afiliado { EsTribunal: true },

            DebeCambiarContrasena = usuario.DebeCambiarContrasena,

            Token = token.Token,
            Vence = token.Vence
        };
    }
}
