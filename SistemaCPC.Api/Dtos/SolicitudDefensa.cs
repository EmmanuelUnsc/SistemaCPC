using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public class SolicitudDefensa
{
    [Required(ErrorMessage = "El número de oficio es obligatorio.")]
    [StringLength(30, ErrorMessage = "El número de oficio tiene como máximo 30 caracteres.")]
    public string NumeroOficio { get; set; } = string.Empty;

    [Required(ErrorMessage = "La universidad es obligatoria.")]
    public int? UniversidadId { get; set; }

    [StringLength(40, ErrorMessage = "La carta tiene como máximo 40 caracteres.")]
    public string? Carta { get; set; }

    [Required(ErrorMessage = "La fecha de la defensa es obligatoria.")]
    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessage = "El tribunal es obligatorio.")]
    public string RegistroTribunal { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "El oficio de la universidad tiene como máximo 60 caracteres.")]
    public string? OficioUniversidad { get; set; }

    public DateOnly? FechaRecepcion { get; set; }

    [StringLength(150, ErrorMessage = "El nombre del estudiante tiene como máximo 150 caracteres.")]
    public string? Estudiante { get; set; }

    public int? CarreraId { get; set; }

    public int? ModalidadId { get; set; }

    public TimeOnly? Hora { get; set; }

    [StringLength(200, ErrorMessage = "La dirección tiene como máximo 200 caracteres.")]
    public string? Direccion { get; set; }

    [StringLength(60, ErrorMessage = "El aula tiene como máximo 60 caracteres.")]
    public string? Aula { get; set; }
}
