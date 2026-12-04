using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Models;

public class Defensa
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string NumeroOficio { get; set; } = string.Empty;

    public int UniversidadId { get; set; }
    public Universidad? Universidad { get; set; }

    [StringLength(40)]
    public string Carta { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }

    public EstadoDefensa Estado { get; set; } = EstadoDefensa.PorPagar;

    [StringLength(60)]
    public string? OficioUniversidad { get; set; }

    public DateOnly? FechaRecepcion { get; set; }

    [StringLength(150)]
    public string? Estudiante { get; set; }

    public int? CarreraId { get; set; }
    public Carrera? Carrera { get; set; }

    public int? ModalidadId { get; set; }
    public Modalidad? Modalidad { get; set; }

    public TimeOnly? Hora { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    [StringLength(60)]
    public string? Aula { get; set; }

    public int AfiliadoId { get; set; }
    public Afiliado? Afiliado { get; set; }

    public ReciboDefensa? Recibo { get; set; }
}
