namespace SistemaCPC.Api.Dtos;

public record AvisoRespuesta(int Id, string Titulo, string Mensaje, DateOnly FechaPublicacion, DateOnly FechaVencimiento,
    string PublicadoPor);
