namespace SistemaCPC.Web.Models;

public class FormularioAfiliado
{
    public string Modo { get; set; } = string.Empty;
    public string Registro { get; set; } = string.Empty;
    public string RegistroOriginal { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Carnet { get; set; } = string.Empty;
    public DateOnly? FechaAfiliacion { get; set; }
    public DateOnly? FechaInicioCobro { get; set; }
    public bool EsTribunal { get; set; }
    public string? Contrasena { get; set; }
    public IFormFile? Foto { get; set; }
    public string? Genero { get; set; }
    public string? Telefono { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string? Correo { get; set; }
    public string? Profesion { get; set; }
    public string? UniversidadEgreso { get; set; }
    public string? Titulos { get; set; }
    public string? Grado { get; set; }
    public string? Documentacion { get; set; }
    public string? TribunalCarrera { get; set; }
    public string? TribunalUniversidad { get; set; }
    public bool TallerAprobado { get; set; }
    public string? ObservacionTribunal { get; set; }
    public string? Baja { get; set; }
    public DateOnly? FechaBaja { get; set; }
}
