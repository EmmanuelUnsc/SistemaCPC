namespace SistemaCPC.Api.Dtos;

public record DefensaRespuesta(int Id, string NumeroOficio, int UniversidadId, string Universidad, string Carta,
    DateOnly Fecha, string RegistroTribunal, string Tribunal, string Estado, string? NumeroRecibo,
    string? OficioUniversidad, DateOnly? FechaRecepcion, string? Estudiante, int? CarreraId, string? Carrera,
    int? ModalidadId, string? Modalidad, TimeOnly? Hora, string? Direccion, string? Aula);
