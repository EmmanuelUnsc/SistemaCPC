using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SistemaCPC.Api.Models;

namespace SistemaCPC.Api.Data;

public static class DatosDemo
{
    private const decimal Aporte = 35;
    private const decimal MontoPorDefensa = 208;
    private static readonly DateOnly InicioDelCobro = new(2018, 10, 1);

    private record DatosAfiliado(int Registro, string Nombre, string Carnet, DateOnly Afiliacion, int MesesQueDebe,
        bool EsTribunal = false, string? MotivoBaja = null, int MesesDesdeLaBaja = 0);

    private record DatosAjuste(int Registro, string Tipo, decimal Monto, string Motivo, int DiasAtras);

    private record DatosDefensa(int Tribunal, int DiasAtras, string Universidad, int? GrupoDeRecibo);

    private record DatosUniversidad(string Nombre, string Direccion, string Autoridad, string Cargo);

    private static readonly DatosUniversidad[] Universidades =
    {
        new("UAGRM", "Av. Busch, Ciudad Universitaria, 2.º anillo", "Lic. Ramiro Céspedes Arauz", "Director de la carrera de Ciencias de la Comunicación Social"),
        new("UPSA", "Av. Paraguá, 4.º anillo", "MSc. Liliana Ortiz Saavedra", "Decana de la Facultad de Humanidades y Comunicación"),
        new("Univalle", "Av. Banzer, 6.º anillo", "Lic. Gonzalo Peña Vaca", "Director académico de la sede Santa Cruz"),
        new("UDABOL", "3.er anillo interno, esquina Radial 17", "MSc. Teresa Antelo Rivero", "Jefa de la carrera de Comunicación"),
        new("UCB", "Av. Cristo Redentor, 6.º anillo", "Lic. Fabián Montaño Suárez", "Director del departamento de Comunicación"),
        new("NUR", "Calle Padre Ceferino Mussani, 2.º anillo", "MSc. Elena Rocha Justiniano", "Decana de la Facultad de Ciencias Sociales")
    };

    private static readonly string[] Carreras =
    {
        "Ciencias de la Comunicación Social", "Comunicación Estratégica y Corporativa", "Marketing y Publicidad",
        "Diseño Gráfico y Comunicación Visual", "Relaciones Públicas", "Comunicación Audiovisual", "Periodismo"
    };

    private static readonly string[] Modalidades =
    {
        "Tesis de grado", "Proyecto de grado", "Trabajo dirigido", "Graduación por excelencia", "Examen de grado"
    };

    private static readonly string[] Estudiantes =
    {
        "Camila Andrea Suárez Rojas", "Bruno Esteban Paz Cuéllar", "Fabiola Inés Vaca Méndez", "Sergio Antonio Rivero Lino",
        "Karen Melissa Ortiz Banegas", "Nicolás Felipe Saucedo Durán", "Alejandra Belén Roca Terrazas", "Tomás Ignacio Justiniano Parada",
        "Micaela Fernanda Antelo Chávez", "Joaquín Andrés Montero Ribera", "Daniela Abigail Flores Vargas", "Matías Gabriel Salvatierra Peña",
        "Paula Victoria Arteaga Soria", "Leonardo José Coimbra Aguilera", "Ximena Lucía Herrera Galarza"
    };

    private static readonly DatosAfiliado[] Afiliados =
    {
        new(1, "María Fernanda Rojas Vaca", "4812736", new(2015, 3, 12), 0),
        new(2, "Juan Carlos Suárez Montaño", "5127394", new(2015, 6, 20), 1),
        new(3, "Ana Lucía Gutiérrez Peña", "4973158", new(2015, 9, 3), 0, true),
        new(4, "Luis Alberto Mendoza Ríos", "5380621", new(2016, 1, 18), 9),
        new(5, "Carla Andrea Justiniano Flores", "6024817", new(2016, 4, 25), 0, true),
        new(6, "Roberto Daniel Arteaga Salvatierra", "5719362", new(2016, 8, 10), 2),
        new(7, "Paola Vanessa Cuéllar Rocha", "6283940", new(2016, 11, 7), 0),
        new(8, "Jorge Luis Banegas Antelo", "4659201", new(2017, 2, 14), 14),
        new(9, "Daniela Soledad Vargas Céspedes", "7031846", new(2017, 5, 22), 1),
        new(10, "Marcelo Andrés Ortiz Paz", "6548213", new(2017, 9, 30), -5),
        new(11, "Verónica Alejandra Méndez Aguilera", "7192530", new(2018, 1, 15), 3),
        new(12, "Fernando José Saucedo Ribera", "5836472", new(2018, 4, 9), 0, true),
        new(13, "Gabriela Patricia Chávez Lino", "7420685", new(2018, 7, 23), 2, MotivoBaja: "Renuncia", MesesDesdeLaBaja: 5),
        new(14, "Diego Armando Quiroga Melgar", "6917354", new(2018, 10, 2), 22),
        new(15, "Claudia Mónica Herrera Zabala", "7658109", new(2019, 1, 28), 1),
        new(16, "Rodrigo Esteban Molina Parada", "8013627", new(2019, 5, 6), 6),
        new(17, "Natalia Beatriz Soria Torrico", "7284961", new(2019, 8, 19), 0),
        new(18, "Álvaro Sebastián Rivero Guzmán", "8245370", new(2019, 11, 11), 1, true),
        new(19, "Lorena Isabel Paz Moreno", "6391058", new(2020, 2, 3), 0, MotivoBaja: "Fallecimiento", MesesDesdeLaBaja: 8),
        new(20, "Ricardo Javier Terrazas Coimbra", "8470216", new(2020, 6, 15), 11),
        new(21, "Silvia Carolina Montero Hurtado", "7915482", new(2020, 9, 21), 0, true),
        new(22, "Hugo Mauricio Villarroel Salazar", "8632795", new(2021, 1, 11), 2),
        new(23, "Mariana Elizabeth Pinto Durán", "9014368", new(2021, 3, 29), 0),
        new(24, "Óscar Gonzalo Camacho Ledezma", "8159043", new(2021, 7, 5), 18),
        new(25, "Valeria Fernanda Ibáñez Roca", "9287514", new(2021, 10, 18), -2),
        new(26, "Pablo Ignacio Rodríguez Montes", "8796120", new(2022, 1, 24), 0),
        new(27, "Andrea Paola Toledo Barba", "9351687", new(2022, 4, 11), 2, true),
        new(28, "Cristian Omar Aguilar Severiche", "9068243", new(2022, 8, 1), 8),
        new(29, "Jimena Alejandra Castro Viruez", "9542731", new(2022, 11, 14), 1),
        new(30, "Mauricio Rafael Lima Égüez", "9173805", new(2023, 2, 20), 0),
        new(31, "Sofía Valentina Ruiz Sandoval", "9625048", new(2023, 5, 8), 5),
        new(32, "Ernesto David Pedraza Vaca", "9408512", new(2023, 8, 28), 3),
        new(33, "Patricia Elena Sánchez Arias", "9736291", new(2023, 12, 4), 0, true),
        new(34, "Gustavo Adolfo Rocha Mercado", "9850634", new(2024, 3, 18), 12),
        new(35, "Lucía Fernanda Ayala Ortiz", "9912473", new(2024, 6, 10), 0),
        new(36, "Wilson Hernán Galarza Peredo", "9487156", new(2024, 9, 23), 7, true),
        new(37, "Carolina Inés Roca Salvatierra", "9963827", new(2025, 1, 13), 1),
        new(38, "Javier Eduardo Flores Ardaya", "9725360", new(2025, 4, 7), 0),
        new(39, "Rosa María Velasco Antezana", "9894215", new(2025, 7, 21), 0),
        new(40, "Miguel Ángel Justiniano Rivero", "9978542", new(2025, 10, 6), 9)
    };

    private static readonly DatosAjuste[] Ajustes =
    {
        new(1, "Saldo inicial sin recibo", 420, "Aportes de 2018 y 2019 pagados en el sistema anterior, sin recibo en archivo.", 40),
        new(8, "Saldo inicial sin recibo", 210, "Aportes pagados antes del sistema según el cuaderno de caja de la oficina.", 32),
        new(22, "Recibo faltante", 105, "Recibo extraviado; el afiliado presentó su copia del recibo de oficina.", 18),
        new(30, "Recibo faltante", 70, "Pago de dos meses en oficina sin recibo registrado; confirmado con el cuaderno de caja.", 9)
    };

    private static readonly DatosDefensa[] Defensas =
    {
        new(3, 160, "UAGRM", 1),
        new(5, 150, "UPSA", 2),
        new(12, 140, "Univalle", 3),
        new(36, 130, "UDABOL", null),
        new(18, 120, "UCB", 4),
        new(21, 105, "NUR", 5),
        new(21, 100, "UAGRM", 5),
        new(27, 90, "UPSA", 6),
        new(33, 75, "Univalle", 7),
        new(3, 60, "UCB", 8),
        new(5, 45, "UDABOL", null),
        new(12, 30, "NUR", null),
        new(18, 20, "UAGRM", null),
        new(27, 12, "UPSA", null),
        new(33, 5, "Univalle", null)
    };

    public static void Cargar(CpcContext context)
    {
        context.Database.Migrate();

        if (context.Afiliados.Any())
        {
            return;
        }

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var hasher = new PasswordHasher<Usuario>();

        var directorio = context.Usuarios.OfType<MiembroDirectorio>().FirstOrDefault(u => u.Registro == "dir01");
        if (directorio == null)
        {
            directorio = new MiembroDirectorio { Registro = "dir01", Nombre = "Directorio (demostración)", Cargo = "Vicepresidencia", Rol = Rol.Directorio };
            directorio.ContrasenaCifrada = hasher.HashPassword(directorio, "dir123");
            context.Usuarios.Add(directorio);
        }

        var administrador = context.Usuarios.OfType<Superadministrador>().FirstOrDefault(u => u.Registro == "admin");
        if (administrador == null)
        {
            administrador = new Superadministrador { Registro = "admin", Nombre = "Superadministrador (demostración)", Cargo = "Presidencia", Rol = Rol.Superadministrador };
            administrador.ContrasenaCifrada = hasher.HashPassword(administrador, "admin123");
            context.Usuarios.Add(administrador);
        }

        var parametros = context.Parametros.OrderBy(p => p.Id).FirstOrDefault();
        if (parametros == null)
        {
            parametros = new Parametros();
            context.Parametros.Add(parametros);
        }
        parametros.AporteMensual = Aporte;
        parametros.MontoPorDefensa = MontoPorDefensa;
        parametros.UmbralInactividad = 4;
        parametros.TopeDefensasMes = 6;
        Anotar(context, hoy.AddDays(-175), directorio.Registro, "Parámetro tope de defensas por mes", 0, 6);

        var afiliados = new Dictionary<int, Afiliado>();
        var pagos = new List<Pago>();

        foreach (var datos in Afiliados)
        {
            var afiliado = new Afiliado
            {
                Registro = datos.Registro.ToString(), Nombre = datos.Nombre, Carnet = datos.Carnet, Rol = Rol.Afiliado,
                FechaAfiliacion = datos.Afiliacion,
                FechaInicioCobro = datos.Afiliacion < InicioDelCobro ? InicioDelCobro : datos.Afiliacion,
                EsTribunal = datos.EsTribunal
            };
            afiliado.ContrasenaCifrada = hasher.HashPassword(afiliado, afiliado.Registro);

            var ajuste = Ajustes.FirstOrDefault(a => a.Registro == datos.Registro);
            var mesesDelAjuste = ajuste == null ? 0 : (int)(ajuste.Monto / Aporte);

            if (datos.MotivoBaja != null)
            {
                var mesesSinBaja = afiliado.MesesTranscurridos(hoy);
                afiliado.FechaBaja = hoy.AddMonths(-datos.MesesDesdeLaBaja);
                afiliado.MotivoBaja = datos.MotivoBaja;
                var mesesNoCobrados = mesesSinBaja - afiliado.MesesTranscurridos(hoy);
                Anotar(context, afiliado.FechaBaja.Value, directorio.Registro,
                    $"Baja por {datos.MotivoBaja} ({afiliado.Registro}) desde {afiliado.FechaBaja:dd/MM/yyyy}",
                    (datos.MesesQueDebe + mesesNoCobrados) * Aporte, datos.MesesQueDebe * Aporte);
            }

            var mesesAPagar = afiliado.MesesTranscurridos(hoy) - datos.MesesQueDebe - mesesDelAjuste;
            var tramo = datos.Registro % 2 == 0 ? 12 : 6;
            var primerMes = new DateOnly(afiliado.FechaInicioCobro.Year, afiliado.FechaInicioCobro.Month, 1);
            var limite = afiliado.FechaBaja ?? hoy.AddDays(-1);

            for (var cubiertos = 0; cubiertos < mesesAPagar; cubiertos += tramo)
            {
                var meses = Math.Min(tramo, mesesAPagar - cubiertos);
                var fecha = primerMes.AddMonths(mesesDelAjuste + cubiertos).AddDays(3 + datos.Registro % 20);
                fecha = fecha < afiliado.FechaAfiliacion ? afiliado.FechaAfiliacion : fecha;
                fecha = fecha > limite ? limite.AddDays(-(datos.Registro % 4)) : fecha;

                var pago = new Pago { Fecha = fecha, MesesCubiertos = meses, Monto = meses * Aporte };
                pago.Origen = datos.Registro % 3 == 0 && fecha >= hoy.AddMonths(-10) ? OrigenPago.Plataforma : OrigenPago.Oficina;
                afiliado.Pagos.Add(pago);
                pagos.Add(pago);
            }

            if (ajuste != null)
            {
                afiliado.Ajustes.Add(new Ajuste
                {
                    Tipo = ajuste.Tipo, Monto = ajuste.Monto, Motivo = ajuste.Motivo, Fecha = hoy.AddDays(-ajuste.DiasAtras),
                    Superadministrador = administrador
                });
                var deuda = afiliado.CalcularDeuda(Aporte, hoy);
                Anotar(context, hoy.AddDays(-ajuste.DiasAtras), administrador.Registro,
                    $"Ajuste {ajuste.Tipo} ({afiliado.Registro}): {ajuste.Motivo}", deuda + ajuste.Monto, deuda);
            }

            afiliados[datos.Registro] = afiliado;
            context.Afiliados.Add(afiliado);
        }

        NumerarRecibos(pagos);
        CompletarFichas(afiliados);
        CargarDefensas(context, afiliados, directorio.Registro, hoy);
        CargarAvisos(context, directorio, hoy);

        context.SaveChanges();
    }

    private static void NumerarRecibos(List<Pago> pagos)
    {
        var ordenados = pagos.OrderBy(p => p.Fecha).ToList();
        var oficina = 1001;
        var plataforma = 1;

        foreach (var pago in ordenados)
        {
            pago.NumeroRecibo = pago.Origen == OrigenPago.Plataforma ? $"P-{plataforma++:0000}" : $"AM {oficina++}";
        }
    }

    private static void CompletarFichas(Dictionary<int, Afiliado> afiliados)
    {
        var grados = new[] { "Lic.", "Lic.", "Lic.", "MSc." };
        var documentacion = new[] { "Completa", "Incompleta", "Completa", "No tiene" };

        foreach (var (registro, afiliado) in afiliados)
        {
            var nombres = afiliado.Nombre.Split(' ');
            var grado = grados[registro % grados.Length];
            var universidad = Universidades[registro % Universidades.Length].Nombre;
            var carrera = Carreras[registro % 3 == 0 ? 0 : registro % Carreras.Length];

            afiliado.Genero = nombres[0].EndsWith('a') ? "Femenino" : "Masculino";
            afiliado.Telefono = $"7{(registro * 7919 % 9000000 + 1000000):0000000}";
            afiliado.FechaNacimiento = new DateOnly(1968 + registro % 30, registro % 12 + 1, registro % 27 + 1);
            afiliado.Correo = $"{Correo(nombres[0])}.{Correo(nombres[^2])}{registro}@correo-demo.bo";
            afiliado.Profesion = $"Licenciatura en {carrera}";
            afiliado.UniversidadEgreso = universidad;
            afiliado.Titulos = grado == "MSc."
                ? $"Licenciatura en {carrera}; Maestría en Comunicación Estratégica"
                : $"Licenciatura en {carrera}";
            afiliado.Grado = grado;
            afiliado.Documentacion = documentacion[registro % documentacion.Length];

            if (afiliado.EsTribunal)
            {
                afiliado.TribunalCarrera = carrera;
                afiliado.TribunalUniversidad = universidad;
                afiliado.TallerAprobado = registro != 36;
                afiliado.ObservacionTribunal = registro switch
                {
                    36 => "Debe aprobar el taller para tribunales antes de su próxima nominación.",
                    33 => "Tiene pendiente la entrega del acta firmada de su última defensa.",
                    _ => null
                };
            }
        }
    }

    private static string Correo(string texto)
    {
        var descompuesto = texto.ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
        return new string(descompuesto.Where(char.IsAsciiLetter).ToArray());
    }

    private static void CargarDefensas(CpcContext context, Dictionary<int, Afiliado> afiliados, string usuario, DateOnly hoy)
    {
        var universidades = Universidades.ToDictionary(u => u.Nombre, u => new Universidad
        {
            Nombre = u.Nombre, Direccion = u.Direccion, Autoridad = u.Autoridad, Cargo = u.Cargo
        });
        var carreras = Carreras.Select(c => new Carrera { Nombre = c }).ToList();
        var modalidades = Modalidades.Select(m => new Modalidad { Nombre = m }).ToList();
        context.Universidades.AddRange(universidades.Values);
        context.Carreras.AddRange(carreras);
        context.Modalidades.AddRange(modalidades);

        var defensas = new List<(DatosDefensa Datos, Defensa Defensa)>();
        var numero = 1;
        var horas = new[] { new TimeOnly(9, 0), new TimeOnly(10, 30), new TimeOnly(15, 0), new TimeOnly(17, 0) };

        foreach (var datos in Defensas.OrderByDescending(d => d.DiasAtras))
        {
            var fecha = hoy.AddDays(-datos.DiasAtras);
            var universidad = universidades[datos.Universidad];
            var defensa = new Defensa
            {
                NumeroOficio = $"OF-{fecha.Year}-{numero:000}", Universidad = universidad,
                Carta = $"Carta N.º {120 + numero}", Fecha = fecha, Estado = EstadoDefensa.PorPagar,
                OficioUniversidad = $"{universidad.Nombre}/DC-{300 + numero}/{fecha.Year}", FechaRecepcion = fecha.AddDays(-12),
                Estudiante = Estudiantes[(numero - 1) % Estudiantes.Length], Carrera = carreras[numero % carreras.Count],
                Modalidad = modalidades[numero % modalidades.Count], Hora = horas[numero % horas.Length],
                Direccion = universidad.Direccion, Aula = $"Aula {numero % 4 + 1}0{numero % 9 + 1}"
            };
            numero++;
            afiliados[datos.Tribunal].Defensas.Add(defensa);
            defensas.Add((datos, defensa));
        }

        var grupos = defensas
            .Where(d => d.Datos.GrupoDeRecibo != null)
            .GroupBy(d => d.Datos.GrupoDeRecibo)
            .OrderBy(g => g.Max(d => d.Defensa.Fecha));
        var recibo = 3001;

        foreach (var grupo in grupos)
        {
            var fechaDePago = grupo.Max(d => d.Defensa.Fecha).AddDays(15);
            var numeroRecibo = $"AM {recibo++}";

            foreach (var (datos, defensa) in grupo)
            {
                var porPagar = defensas.Count(d => d.Datos.Tribunal == datos.Tribunal
                    && d.Defensa.Fecha <= fechaDePago && d.Defensa.Estado == EstadoDefensa.PorPagar);
                defensa.Estado = EstadoDefensa.Pagada;
                defensa.Recibo = new ReciboDefensa { NumeroRecibo = numeroRecibo, Fecha = fechaDePago, Monto = MontoPorDefensa };
                Anotar(context, fechaDePago, usuario,
                    $"Pago de la defensa {defensa.NumeroOficio} ({datos.Tribunal}), recibo {numeroRecibo}: saldo de defensas del tribunal",
                    porPagar * MontoPorDefensa, (porPagar - 1) * MontoPorDefensa);
            }
        }
    }

    private static void CargarAvisos(CpcContext context, MiembroDirectorio directorio, DateOnly hoy)
    {
        var avisos = new[]
        {
            ("Cierre de oficina por feriado",
                "La oficina del Colegio permanecerá cerrada por el feriado. Los aportes se pueden pagar en la plataforma.", 45, -30),
            ("Recordatorio de aportes",
                "El aporte mensual es de Bs 35. Quien acumule más de 4 meses de deuda pasa a estado inactivo y no puede ser nominado como tribunal.", 10, 20),
            ("Taller para tribunales",
                "Taller sobre criterios de evaluación de defensas de grado para los afiliados habilitados como tribunal. Inscripciones en secretaría.", 6, 25),
            ("Asamblea general ordinaria",
                "Se convoca a todos los afiliados a la asamblea general ordinaria. Orden del día: informe del directorio, estado de aportes y plan de actividades.", 3, 12)
        };

        foreach (var (titulo, mensaje, publicado, vence) in avisos)
        {
            context.Avisos.Add(new Aviso
            {
                Titulo = titulo, Mensaje = mensaje, FechaPublicacion = hoy.AddDays(-publicado),
                FechaVencimiento = hoy.AddDays(vence), MiembroDirectorio = directorio
            });
        }
    }

    private static void Anotar(CpcContext context, DateOnly fecha, string usuario, string motivo, decimal anterior, decimal nuevo)
    {
        context.Bitacora.Add(new RegistroBitacora
        {
            Fecha = fecha.ToDateTime(new TimeOnly(10, 30), DateTimeKind.Local).ToUniversalTime(),
            Usuario = usuario,
            Motivo = motivo,
            ValorAnterior = anterior,
            ValorNuevo = nuevo
        });
    }
}
