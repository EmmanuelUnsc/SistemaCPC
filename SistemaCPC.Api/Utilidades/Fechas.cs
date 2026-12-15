namespace SistemaCPC.Api.Utilidades;

public static class Fechas
{
    // La fecha de hoy, para las reglas que dependen del día (deuda, vencimientos, fechas futuras).
    public static DateOnly Hoy => DateOnly.FromDateTime(DateTime.Today);
}
