using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using SistemaCPC.Web.Filtros;
using SistemaCPC.Web.Servicios;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add<FiltroErroresApi>();

    opciones.Filters.Add<FiltroCambioContrasena>();

    opciones.ModelBinderProviders.Insert(
        0, new ProveedorBinderDecimal());
});

builder.Services.AddHttpClient("Api", cliente =>
    cliente.BaseAddress = new Uri(builder.Configuration["ApiUrl"]!));
builder.Services.AddHttpContextAccessor();
builder.Services.AddHealthChecks();

// Las claves que cifran la cookie de sesión se guardan en disco: si la Web se reinicia, nadie pierde la sesión.
var protector = builder.Services.AddDataProtection()
    .SetApplicationName("SistemaCPC.Web")
    .PersistKeysToFileSystem(new DirectoryInfo(
        builder.Configuration["ClavesDeSesion"] ?? Path.Combine(builder.Environment.ContentRootPath, "claves-de-sesion")));
if (OperatingSystem.IsWindows())
{
    protector.ProtectKeysWithDpapi(); // en disco quedan cifradas con la cuenta de Windows
}

// Detrás del túnel HTTPS (cloudflared, en el mismo equipo) la Web recibe HTTP: así sabe que el original era HTTPS.
builder.Services.Configure<ForwardedHeadersOptions>(opciones =>
    opciones.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

// Patrón Proxy
builder.Services.AddScoped<IServicioAutenticacion, ProxyAutenticacion>();
builder.Services.AddScoped<ProxyApi>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Cuenta/Login";
        opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        opciones.SlidingExpiration = true;
    });

var app = builder.Build();

app.Use(async (contexto, siguiente) =>
{
    contexto.Response.OnStarting(() =>
    {
        var encabezados = contexto.Response.Headers;

        encabezados["X-Content-Type-Options"] = "nosniff";
        encabezados["X-Frame-Options"] = "DENY";
        encabezados["Referrer-Policy"] = "strict-origin-when-cross-origin";
        encabezados["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

        return Task.CompletedTask;
    });

    await siguiente();
});

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapHealthChecks("/salud");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
