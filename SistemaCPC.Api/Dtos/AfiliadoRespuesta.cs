namespace SistemaCPC.Api.Dtos;

public record AfiliadoRespuesta(string Registro, string Nombre, string Carnet, DateOnly FechaAfiliacion,
    DateOnly FechaInicioCobro, bool EsTribunal, bool TieneFoto, string Estado, int MesesAdeudados, decimal Deuda,
    DateOnly? FechaBaja, string? MotivoBaja, string? Genero, string? Telefono, DateOnly? FechaNacimiento,
    string? Correo, string? Profesion, string? UniversidadEgreso, string? Titulos, string? Grado, string? Documentacion,
    string? TribunalCarrera, string? TribunalUniversidad, bool TallerAprobado, string? ObservacionTribunal);
