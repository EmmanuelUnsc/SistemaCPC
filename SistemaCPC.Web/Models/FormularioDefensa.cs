namespace SistemaCPC.Web.Models;

public class FormularioDefensa
{
    public int? Id { get; set; }
    public string? NumeroOficio { get; set; }
    public int? UniversidadId { get; set; }
    public string? Carta { get; set; }
    public DateOnly? Fecha { get; set; }
    public string? RegistroTribunal { get; set; }
    public string? OficioUniversidad { get; set; }
    public DateOnly? FechaRecepcion { get; set; }
    public string? Estudiante { get; set; }
    public int? CarreraId { get; set; }
    public int? ModalidadId { get; set; }
    public TimeOnly? Hora { get; set; }
    public string? Direccion { get; set; }
    public string? Aula { get; set; }
}
