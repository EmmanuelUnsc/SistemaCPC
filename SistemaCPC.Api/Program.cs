using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SistemaCPC.Api.Configuracion;
using SistemaCPC.Api.Data;
using SistemaCPC.Api.Reportes;
using SistemaCPC.Api.Seguridad;
using SistemaCPC.Api.Servicios;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using SistemaCPC.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(opciones => opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddOpenApi(opciones => opciones.AddDocumentTransformer((documento, contexto, cancelacion) =>
{
    documento.Components ??= new OpenApiComponents();
    documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
    documento.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Token que devuelve POST /api/auth/login"
    };
    documento.Security ??= new List<OpenApiSecurityRequirement>();
    documento.Security.Add(new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = new List<string>()
    });
    return Task.CompletedTask;
}));

var opcionesToken = builder.Configuration.GetSection("Token").Get<OpcionesToken>()!;

// Fuera de desarrollo, la clave que firma los tokens tiene que venir de Token__Clave, no del repositorio.
if (!builder.Environment.IsDevelopment()
    && (opcionesToken.Clave.StartsWith("clave-de-desarrollo") || opcionesToken.Clave.Length < 32))
{
    throw new InvalidOperationException("Configure Token__Clave con una clave propia de 32 caracteres o más.");
}
builder.Services.AddSingleton(opcionesToken);
builder.Services.AddSingleton<EmisorToken>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = opcionesToken.Emisor,
            ValidAudience = opcionesToken.Emisor,
            IssuerSigningKey = opcionesToken.Llave(),
            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();
var intentosPorMinuto = builder.Configuration.GetValue<int>(
    "InicioDeSesion:IntentosPorMinuto", 5);

builder.Services.AddRateLimiter(opciones =>
{
    opciones.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    opciones.AddPolicy("inicio-de-sesion", contexto =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: contexto.Connection.RemoteIpAddress
                ?.ToString() ?? "desconocida",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = intentosPorMinuto,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    opciones.OnRejected = async (contexto, cancelacion) =>
    {
        await contexto.HttpContext.Response.WriteAsJsonAsync(
            new ErrorRespuesta(
                "Demasiados intentos. Espere un minuto y vuelva a intentar."),
            cancellationToken: cancelacion);
    };
});

builder.Services.AddDbContext<CpcContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CpcConexion")));
builder.Services.AddScoped<ServicioBitacora>();

// Patrón Singleton
builder.Services.AddSingleton<ParametrosSistema>();

// Patrón Builder: director
builder.Services.AddScoped<ServicioReportes>();

// Patrón Facade
builder.Services.AddScoped<EstadoDeCuenta>();

// Patrón Decorator
builder.Services.AddScoped<ServicioAjustes>();
builder.Services.AddScoped<ServicioPagos>();
builder.Services.AddScoped(sp => new ServicioConBitacora(
    sp.GetRequiredService<ServicioAjustes>(), sp.GetRequiredService<ServicioPagos>(),
    sp.GetRequiredService<CpcContext>(), sp.GetRequiredService<EstadoDeCuenta>()));
builder.Services.AddScoped<IServicioAjustes>(sp => sp.GetRequiredService<ServicioConBitacora>());
builder.Services.AddScoped<IServicioPagos>(sp => sp.GetRequiredService<ServicioConBitacora>());

// Patrón Adapter
builder.Services.AddScoped<IExportador, ExportadorExcel>();

var app = builder.Build();
app.Use(async (contexto, siguiente) =>
{
    contexto.Response.OnStarting(() =>
    {
        contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";

        return Task.CompletedTask;
    });

    await siguiente();
});

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CpcContext>();
    if (builder.Configuration.GetValue<bool>("DatosDemo"))
    {
        DatosDemo.Cargar(context);
    }
    else if (app.Environment.IsDevelopment())
    {
        DatosIniciales.Cargar(context);
    }
    else
    {
        DatosIniciales.CargarProduccion(context, builder.Configuration["AdminInicial:Contrasena"]);
    }
    app.Services.GetRequiredService<ParametrosSistema>().Cargar(context.Parametros.First());
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones => opciones.SwaggerEndpoint("/openapi/v1.json", "SistemaCPC API"));
}

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
public partial class Program
{
}