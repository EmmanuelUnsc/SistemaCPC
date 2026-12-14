namespace SistemaCPC.Web.Models;

public record AvisoDatos(int Id, string Titulo, string Mensaje, DateOnly FechaPublicacion, DateOnly FechaVencimiento,
    string PublicadoPor);
