namespace SistemaCPC.Api.Models;

public enum EstadoAfiliado
{
    Activo,
    Inactivo,
    Renunciado,
    Fallecido
}

public enum EstadoDefensa
{
    PorPagar,
    Pagada
}

public enum OrigenPago
{
    Plataforma,
    Oficina
}

public enum Rol
{
    Afiliado,
    Directorio,
    Superadministrador
}
