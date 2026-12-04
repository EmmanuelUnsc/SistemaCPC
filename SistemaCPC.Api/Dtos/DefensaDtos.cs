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

public record DefensaRespuesta(int Id, string NumeroOficio, int UniversidadId, string Universidad, string Carta,
    DateOnly Fecha, string RegistroTribunal, string Tribunal, string Estado, string? NumeroRecibo,
    string? OficioUniversidad, DateOnly? FechaRecepcion, string? Estudiante, int? CarreraId, string? Carrera,
    int? ModalidadId, string? Modalidad, TimeOnly? Hora, string? Direccion, string? Aula);

public record DefensaGuardadaRespuesta : DefensaRespuesta
{
    public DefensaGuardadaRespuesta(DefensaRespuesta defensa, List<string> advertencias) : base(defensa)
    {
        Advertencias = advertencias;
    }

    public List<string> Advertencias { get; }
}

public class PagoDefensaSolicitud
{
    [Required(ErrorMessage = "El número de recibo es obligatorio.")]
    [StringLength(20, ErrorMessage = "El número de recibo tiene como máximo 20 caracteres.")]
    public string NumeroRecibo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha del recibo es obligatoria.")]
    public DateOnly? Fecha { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El monto debe ser mayor a 0.")]
    public decimal? Monto { get; set; }
}

public record ReciboDefensaRespuesta(int DefensaId, string NumeroOficio, string NumeroRecibo, DateOnly Fecha,
    decimal Monto, string Tribunal, decimal SaldoAnterior, decimal SaldoNuevo);
