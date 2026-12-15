namespace SistemaCPC.Api.Utilidades;

public static class Texto
{
    // Los datos opcionales vacíos se guardan como null y los demás sin espacios sobrantes.
    public static string? Limpiar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
