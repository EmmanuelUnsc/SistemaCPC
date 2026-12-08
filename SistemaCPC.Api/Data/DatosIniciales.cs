using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Models;

namespace SistemaCPC.Api.Data;

public static class DatosIniciales
{
    public static void Cargar(CpcContext context)
    {
        context.Database.Migrate();

        var hasher = new PasswordHasher<Usuario>();

        if (!context.Usuarios.Any())
        {
            var usuarios = new List<(Usuario Usuario, string Contrasena)>
            {
                (new Superadministrador { Registro = "admin", Nombre = "Superadministrador de prueba", Cargo = "Presidencia", Rol = Rol.Superadministrador }, "admin123"),
                (new MiembroDirectorio { Registro = "dir01", Nombre = "Directorio de prueba", Cargo = "Vicepresidencia", Rol = Rol.Directorio }, "dir123"),
                (new Afiliado { Registro = "0457", Nombre = "Afiliado de prueba", Rol = Rol.Afiliado }, "0457")
            };

            foreach (var (usuario, contrasena) in usuarios)
            {
                usuario.ContrasenaCifrada = hasher.HashPassword(usuario, contrasena);
                context.Usuarios.Add(usuario);
            }

            context.SaveChanges();
        }

        CargarCatalogos(context);

        if (context.Parametros.Any())
        {
            return;
        }

        context.Parametros.Add(new Parametros { AporteMensual = 35, MontoPorDefensa = 208, UmbralInactividad = 4, TopeDefensasMes = 0 });

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        var afiliado1 = context.Afiliados.First(a => a.Registro == "0457");
        afiliado1.Carnet = "1000001";
        afiliado1.FechaAfiliacion = new DateOnly(2020, 1, 15);
        afiliado1.FechaInicioCobro = new DateOnly(2020, 2, 1);
        afiliado1.EsTribunal = true;

        var afiliado2 = new Afiliado
        {
            Registro = "0458", Nombre = "Afiliado de prueba 2", Rol = Rol.Afiliado, Carnet = "1000002",
            FechaAfiliacion = new DateOnly(2025, 3, 10), FechaInicioCobro = new DateOnly(2025, 4, 1)
        };
        afiliado2.ContrasenaCifrada = hasher.HashPassword(afiliado2, "0458");
        context.Afiliados.Add(afiliado2);

        var meses = afiliado1.MesesTranscurridos(hoy) - 3;
        afiliado1.Pagos.Add(new Pago { NumeroRecibo = "R-0990", Fecha = hoy.AddMonths(-4), Monto = meses * 35, MesesCubiertos = meses, Origen = OrigenPago.Oficina });

        var universidadA = context.Universidades.First(u => u.Nombre == "Universidad A");
        var universidadB = context.Universidades.First(u => u.Nombre == "Universidad B");
        var pagada = new Defensa
        {
            NumeroOficio = "OF-215/2026", Universidad = universidadB, Carta = "Carta N.º 90", Fecha = hoy.AddDays(-40),
            Estado = EstadoDefensa.Pagada,
            Recibo = new ReciboDefensa { NumeroRecibo = "RD-0101", Fecha = hoy.AddDays(-25), Monto = 208 }
        };
        afiliado1.Defensas.Add(pagada);
        afiliado1.Defensas.Add(new Defensa { NumeroOficio = "OF-240/2026", Universidad = universidadA, Carta = "Carta N.º 98", Fecha = hoy.AddDays(-10) });

        context.SaveChanges();
    }

    // Producción: no se crean usuarios, catálogos ni datos de prueba. Si la base está vacía, solo el
    // superadministrador inicial (con la contraseña de AdminInicial__Contrasena) y los parámetros del Colegio.
    public static void CargarProduccion(CpcContext context, string? contrasenaAdmin)
    {
        context.Database.Migrate();

        if (!context.Usuarios.Any())
        {
            if (string.IsNullOrWhiteSpace(contrasenaAdmin) || contrasenaAdmin.Length < 8)
            {
                throw new InvalidOperationException(
                    "La base está vacía: configure AdminInicial__Contrasena (8 caracteres o más) para crear el superadministrador inicial.");
            }

            var admin = new Superadministrador { Registro = "admin", Nombre = "Superadministrador", Cargo = "Presidencia", Rol = Rol.Superadministrador };
            admin.ContrasenaCifrada = new PasswordHasher<Usuario>().HashPassword(admin, contrasenaAdmin);
            context.Usuarios.Add(admin);
        }

        if (!context.Parametros.Any())
        {
            context.Parametros.Add(new Parametros { AporteMensual = 35, MontoPorDefensa = 208, UmbralInactividad = 4, TopeDefensasMes = 0 });
        }

        context.SaveChanges();
    }

    private static void CargarCatalogos(CpcContext context)
    {
        if (!context.Universidades.Any())
        {
            context.Universidades.AddRange(
                new Universidad { Nombre = "Universidad A", Direccion = "Av. de prueba 100", Autoridad = "Autoridad de prueba A", Cargo = "Director de carrera" },
                new Universidad { Nombre = "Universidad B", Direccion = "Calle de prueba 200", Autoridad = "Autoridad de prueba B", Cargo = "Decano" });
        }

        if (!context.Carreras.Any())
        {
            context.Carreras.AddRange(new Carrera { Nombre = "Ciencias de la Comunicación" }, new Carrera { Nombre = "Comunicación Social" });
        }

        if (!context.Modalidades.Any())
        {
            context.Modalidades.AddRange(new Modalidad { Nombre = "Tesis de grado" }, new Modalidad { Nombre = "Proyecto de grado" },
                new Modalidad { Nombre = "Examen de grado" });
        }

        context.SaveChanges();
    }
}
