using Microsoft.Extensions.Caching.Memory;

namespace SistemaCPC.Api.Seguridad;

// Cuenta los ingresos fallidos de cada registro, no los de la IP: la API siempre ve la IP de la Web.
public class IntentosDeIngreso
{
    private readonly IMemoryCache _cache;
    private readonly int _maximo;
    private readonly object _candado = new();

    public IntentosDeIngreso(IMemoryCache cache, IConfiguration configuracion)
    {
        _cache = cache;
        _maximo = configuracion.GetValue("InicioDeSesion:IntentosPorMinuto", 5);
    }

    public bool EstaBloqueado(string registro)
    {
        lock (_candado)
        {
            return _cache.TryGetValue(Clave(registro), out Contador? contador)
                && contador!.Fallos >= _maximo;
        }
    }

    public void RegistrarFallo(string registro)
    {
        lock (_candado)
        {
            // El vencimiento se fija con el primer fallo y los siguientes no lo extienden.
            var contador = _cache.GetOrCreate(Clave(registro), entrada =>
            {
                entrada.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                return new Contador();
            })!;

            contador.Fallos++;
        }
    }

    public void Limpiar(string registro)
    {
        lock (_candado)
        {
            _cache.Remove(Clave(registro));
        }
    }

    // SQL Server ignora mayúsculas y espacios finales al buscar el registro; aquí también.
    private static string Clave(string registro) =>
        "intentos:" + registro.TrimEnd().ToUpperInvariant();

    private sealed class Contador
    {
        public int Fallos { get; set; }
    }
}
