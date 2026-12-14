using Xunit;

namespace SistemaCPC.Pruebas;

public class ContextoPruebasTest
{
    [Fact]
    public void ContextoContieneParametrosDelColegio()
    {
        using var entorno = new ContextoPruebas();

        var parametros = entorno.Contexto.Parametros.Single();

        Assert.Equal(35m, parametros.AporteMensual);
        Assert.Equal(208m, parametros.MontoPorDefensa);
        Assert.Equal(4, parametros.UmbralInactividad);
        Assert.Equal(0, parametros.TopeDefensasMes);
    }
}
