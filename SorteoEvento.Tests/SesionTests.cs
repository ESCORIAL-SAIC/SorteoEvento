using System.Text;
using SorteoEvento.Web;

namespace SorteoEvento.Tests;

public class SesionTests
{
    static string Jwt(string payload)
    {
        static string B64(string s) => Convert.ToBase64String(Encoding.UTF8.GetBytes(s)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        return $"{B64("{\"alg\":\"HS256\"}")}.{B64(payload)}.firma";
    }

    static long En(int horas) => DateTimeOffset.UtcNow.AddHours(horas).ToUnixTimeSeconds();

    [Fact]
    public void Leer_TomaNombreYRol()
        => Assert.Equal(("ana", "1"), Sesion.Leer(Jwt($"{{\"unique_name\":\"ana\",\"role\":\"1\",\"exp\":{En(8)}}}")));

    [Fact]
    public void Leer_AceptaClaimsConNombreLargo()
        => Assert.Equal(("luis", "2"), Sesion.Leer(Jwt(
            $"{{\"http://schemas.microsoft.com/ws/2008/06/identity/claims/name\":\"luis\",\"http://schemas.microsoft.com/ws/2008/06/identity/claims/role\":\"2\",\"exp\":{En(1)}}}")));

    [Fact]
    public void Leer_Vencido_EsNulo()
        => Assert.Null(Sesion.Leer(Jwt($"{{\"unique_name\":\"ana\",\"role\":\"1\",\"exp\":{En(-1)}}}")));

    [Theory]
    [InlineData("")]
    [InlineData("a.b")]
    [InlineData("a.%%%.c")]
    [InlineData("a.e30.c")] // payload "{}" sin claims: no rompe, pero queda sin rol
    public void Leer_Malformado_NoLanza(string jwt)
    {
        var r = Sesion.Leer(jwt);
        Assert.True(r is null || r.Value.Rol == "");
    }
}
