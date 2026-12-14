using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SistemaCPC.Web.Seguridad;

public static class RolesDelToken
{
    public static List<Claim> Leer(string token)
    {
        var lector = new JwtSecurityTokenHandler();

        if (!lector.CanReadToken(token))
        {
            return new List<Claim>();
        }

        try
        {
            var jwt = lector.ReadJwtToken(token);

            return jwt.Claims
                .Where(c => c.Type == "role")
                .Select(c => c.Value)
                .Distinct()
                .Select(rol => new Claim(ClaimTypes.Role, rol))
                .ToList();
        }
        catch (ArgumentException)
        {
            return new List<Claim>();
        }
    }
}
