using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SistemaCPC.Api.Data;

namespace SistemaCPC.Pruebas.Integracion;

public class ApiPruebas : IDisposable
{
    public string NombreBase { get; } =
        $"SistemaCPC_Pruebas_{Guid.NewGuid():N}";

    private readonly string cadenaConexion;
    private readonly FabricaApi fabrica;

    public ApiPruebas() : this(1000)
    {
    }

    protected ApiPruebas(int intentosPorMinuto)
    {
        cadenaConexion =
            $@"Server=(localdb)\MSSQLLocalDB;Database={NombreBase};Trusted_Connection=True;TrustServerCertificate=True";

        fabrica = new FabricaApi(cadenaConexion, intentosPorMinuto);
    }

    public HttpClient CrearCliente()
    {
        return fabrica.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    public void Dispose()
    {
        try
        {
            fabrica.Dispose();
        }
        finally
        {
            var opciones =
                new DbContextOptionsBuilder<CpcContext>()
                    .UseSqlServer(cadenaConexion)
                    .Options;

            using var contexto = new CpcContext(opciones);

            contexto.Database.EnsureDeleted();
        }
    }

    private sealed class FabricaApi
        : WebApplicationFactory<Program>
    {
        private readonly string conexion;
        private readonly int intentosPorMinuto;

        public FabricaApi(string conexion, int intentosPorMinuto)
        {
            this.conexion = conexion;
            this.intentosPorMinuto = intentosPorMinuto;
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureHostConfiguration(configuracion =>
            {
                configuracion.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["environment"] = "Development",
                        ["ConnectionStrings:CpcConexion"] = conexion,
                        ["DatosDemo"] = "false",
                        ["InicioDeSesion:IntentosPorMinuto"] =
                            intentosPorMinuto.ToString(),
                        ["Token:Clave"] =
                            Guid.NewGuid().ToString("N") +
                            Guid.NewGuid().ToString("N")
                    });
            });

            return base.CreateHost(builder);
        }

        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureServices((contexto, servicios) =>
            {
                var conexionActual = contexto.Configuration
                    .GetConnectionString("CpcConexion");

                if (conexionActual != conexion)
                {
                    throw new InvalidOperationException(
                        "La API no está utilizando la base de pruebas.");
                }

                if (contexto.Configuration.GetValue<bool>("DatosDemo"))
                {
                    throw new InvalidOperationException(
                        "Los datos demo deben estar desactivados.");
                }
            });
        }
    }
}
