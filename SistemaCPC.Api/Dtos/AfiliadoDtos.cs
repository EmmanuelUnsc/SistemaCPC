using System.ComponentModel.DataAnnotations;

namespace SistemaCPC.Api.Dtos;

public abstract class DatosAdicionalesAfiliado
{
    [StringLength(20, ErrorMessage = "El género tiene como máximo 20 caracteres.")]
    public string? Genero { get; set; }

    [StringLength(30, ErrorMessage = "El teléfono tiene como máximo 30 caracteres.")]
    public string? Telefono { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(120, ErrorMessage = "El correo tiene como máximo 120 caracteres.")]
    public string? Correo { get; set; }

    [StringLength(100, ErrorMessage = "La profesión tiene como máximo 100 caracteres.")]
    public string? Profesion { get; set; }

    [StringLength(80, ErrorMessage = "La universidad de egreso tiene como máximo 80 caracteres.")]
    public string? UniversidadEgreso { get; set; }

    [StringLength(200, ErrorMessage = "Los títulos tienen como máximo 200 caracteres.")]
    public string? Titulos { get; set; }

    [StringLength(30, ErrorMessage = "El grado académico tiene como máximo 30 caracteres.")]
    public string? Grado { get; set; }

    [StringLength(100, ErrorMessage = "La documentación tiene como máximo 100 caracteres.")]
    public string? Documentacion { get; set; }

    [StringLength(100, ErrorMessage = "La carrera del tribunal tiene como máximo 100 caracteres.")]
    public string? TribunalCarrera { get; set; }

    [StringLength(80, ErrorMessage = "La universidad del tribunal tiene como máximo 80 caracteres.")]
    public string? TribunalUniversidad { get; set; }

    public bool TallerAprobado { get; set; }

    [StringLength(300, ErrorMessage = "La observación del tribunal tiene como máximo 300 caracteres.")]
    public string? ObservacionTribunal { get; set; }
}

public class AfiliadoSolicitud : DatosAdicionalesAfiliado
{
    [Required(ErrorMessage = "El registro es obligatorio.")]
    [StringLength(20, ErrorMessage = "El registro tiene como máximo 20 caracteres.")]
    public string Registro { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre tiene como máximo 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El carnet tiene como máximo 20 caracteres.")]
    public string? Carnet { get; set; }

    [Required(ErrorMessage = "La fecha de afiliación es obligatoria.")]
    public DateOnly? FechaAfiliacion { get; set; }

    [Required(ErrorMessage = "La fecha de inicio de cobro es obligatoria.")]
    public DateOnly? FechaInicioCobro { get; set; }

    public bool EsTribunal { get; set; }

    [StringLength(100, MinimumLength = 4, ErrorMessage = "La contraseña debe tener entre 4 y 100 caracteres.")]
    public string? Contrasena { get; set; }
}

public class ActualizarAfiliadoSolicitud : DatosAdicionalesAfiliado
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, ErrorMessage = "El nombre tiene como máximo 120 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "El carnet tiene como máximo 20 caracteres.")]
    public string? Carnet { get; set; }

    [Required(ErrorMessage = "La fecha de afiliación es obligatoria.")]
    public DateOnly? FechaAfiliacion { get; set; }

    [Required(ErrorMessage = "La fecha de inicio de cobro es obligatoria.")]
    public DateOnly? FechaInicioCobro { get; set; }

    public bool EsTribunal { get; set; }

    [StringLength(100, MinimumLength = 4, ErrorMessage = "La contraseña debe tener entre 4 y 100 caracteres.")]
    public string? Contrasena { get; set; }
}

public class BajaSolicitud
{
    [Required(ErrorMessage = "El motivo de la baja es obligatorio.")]
    [RegularExpression("^(Renuncia|Fallecimiento)$", ErrorMessage = "El motivo de la baja es Renuncia o Fallecimiento.")]
    public string Motivo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de la baja es obligatoria.")]
    public DateOnly? Fecha { get; set; }
}

public record AfiliadoRespuesta(string Registro, string Nombre, string Carnet, DateOnly FechaAfiliacion,
    DateOnly FechaInicioCobro, bool EsTribunal, bool TieneFoto, string Estado, int MesesAdeudados, decimal Deuda,
    DateOnly? FechaBaja, string? MotivoBaja, string? Genero, string? Telefono, DateOnly? FechaNacimiento,
    string? Correo, string? Profesion, string? UniversidadEgreso, string? Titulos, string? Grado, string? Documentacion,
    string? TribunalCarrera, string? TribunalUniversidad, bool TallerAprobado, string? ObservacionTribunal);
