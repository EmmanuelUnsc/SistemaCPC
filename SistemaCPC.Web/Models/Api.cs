namespace SistemaCPC.Web.Models;

public record AnioAdeudado(int Anio, List<string> Meses, decimal Monto);

public record PagoDelHistorial(string NumeroRecibo, DateOnly Fecha, decimal Monto, int MesesCubiertos);

public record AjusteDelHistorial(string Tipo, DateOnly Fecha, decimal Monto, string Motivo);

public record EstadoCuenta(string Registro, string Nombre, string Estado, int MesesAdeudados, decimal Deuda,
    decimal AporteMensual, List<AnioAdeudado> MesesPorAnio, List<PagoDelHistorial> Pagos, List<AjusteDelHistorial> Ajustes);

public record PagoRegistrado(string NumeroRecibo, DateOnly Fecha, decimal Monto, int MesesCubiertos, string Origen,
    string? Detalle, string? Universidad);

public record AfiliadoDatos(string Registro, string Nombre, string Carnet, DateOnly FechaAfiliacion,
    DateOnly FechaInicioCobro, bool EsTribunal, bool TieneFoto, string Estado, int MesesAdeudados, decimal Deuda,
    DateOnly? FechaBaja, string? MotivoBaja, string? Genero, string? Telefono, DateOnly? FechaNacimiento,
    string? Correo, string? Profesion, string? UniversidadEgreso, string? Titulos, string? Grado, string? Documentacion,
    string? TribunalCarrera, string? TribunalUniversidad, bool TallerAprobado, string? ObservacionTribunal);

public record AjusteRegistrado(string Tipo, decimal Monto, string Motivo, DateOnly Fecha);

public record RegistroBitacora(DateTime Fecha, string Usuario, string Motivo, decimal ValorAnterior, decimal ValorNuevo);

public record DefensaDatos(int Id, string NumeroOficio, int UniversidadId, string Universidad, string Carta,
    DateOnly Fecha, string RegistroTribunal, string Tribunal, string Estado, string? NumeroRecibo,
    string? OficioUniversidad, DateOnly? FechaRecepcion, string? Estudiante, int? CarreraId, string? Carrera,
    int? ModalidadId, string? Modalidad, TimeOnly? Hora, string? Direccion, string? Aula);

public record UniversidadDatos(int Id, string Nombre, string? Direccion, string? Autoridad, string? Cargo, int Defensas);

public record CatalogoDatos(int Id, string Nombre, int Defensas);

public record DefensaGuardada(int Id, string NumeroOficio, string Tribunal, List<string> Advertencias);

public record ReciboDefensaRegistrado(int DefensaId, string NumeroOficio, string NumeroRecibo, DateOnly Fecha,
    decimal Monto, string Tribunal, decimal SaldoAnterior, decimal SaldoNuevo);

public record DefensaDelTribunal(string NumeroOficio, string Universidad, DateOnly Fecha, string Estado);

public record SaldoTribunal(string Registro, string Nombre, int DefensasPorPagar, decimal MontoPorCobrar,
    decimal DeudaAportes, decimal SaldoNeto, List<DefensaDelTribunal> Defensas);

public record AvisoDatos(int Id, string Titulo, string Mensaje, DateOnly FechaPublicacion, DateOnly FechaVencimiento,
    string PublicadoPor);

public record ParametrosDatos(decimal AporteMensual, decimal MontoPorDefensa, int UmbralInactividad, int TopeDefensasMes);

public class ReporteDatos
{
    public string Titulo { get; set; } = string.Empty;
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
    public List<string> Columnas { get; set; } = new();
    public List<List<string>> Filas { get; set; } = new();
    public Dictionary<string, int> Totales { get; set; } = new();
}

public class PantallaDefensas
{
    public List<DefensaDatos> Defensas { get; set; } = new();
    public List<AfiliadoDatos> Tribunales { get; set; } = new();
    public List<UniversidadDatos> Universidades { get; set; } = new();
    public List<CatalogoDatos> Carreras { get; set; } = new();
    public List<CatalogoDatos> Modalidades { get; set; } = new();
    public int TopeDefensasMes { get; set; }
}

public class PantallaPagoDefensa
{
    public List<DefensaDatos> PorPagar { get; set; } = new();
    public List<DefensaDatos> Pagadas { get; set; } = new();
    public decimal MontoPorDefensa { get; set; }
}

public class PantallaReporte
{
    public ReporteDatos? Reporte { get; set; }
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
}

public class PantallaPagos
{
    public string? Registro { get; set; }
    public EstadoCuenta? Afiliado { get; set; }
    public List<PagoRegistrado> Pagos { get; set; } = new();
}

public class PantallaAjustes
{
    public string? Registro { get; set; }
    public EstadoCuenta? Afiliado { get; set; }
    public List<RegistroBitacora> Bitacora { get; set; } = new();
}

public class PantallaCatalogos
{
    public string Tipo { get; set; } = "universidades";
    public List<UniversidadDatos> Universidades { get; set; } = new();
    public List<CatalogoDatos> Elementos { get; set; } = new();
}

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

public static class Formato
{
    public static string Bs(decimal monto) => $"Bs {monto:0.##}";
    public static decimal Numero(string texto) =>
        decimal.TryParse(texto.Replace(',', '.'), System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture, out var numero) ? numero : 0;
    public static string Fecha(DateOnly fecha) => fecha.ToString("dd/MM/yyyy");
    public static string Fecha(DateTime fecha) => fecha.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    public static string ColorEstado(string estado) => estado switch
    {
        "Activo" => "text-bg-success",
        "Inactivo" => "text-bg-danger",
        _ => "text-bg-secondary"
    };
}
