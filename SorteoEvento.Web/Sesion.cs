using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;

namespace SorteoEvento.Web;

/// <summary>Token JWT en sessionStorage + claims leídos del payload. La seguridad real es del servidor.</summary>
public class Sesion(IJSInProcessRuntime js)
{
    const string Clave = "token";
    const string ClaimRol = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    const string ClaimNombre = "http://schemas.microsoft.com/ws/2008/06/identity/claims/name";

    public event Action? Cambio;

    public string? Token { get; private set; }
    public string Nombre { get; private set; } = "";
    public string Rol { get; private set; } = "";
    public int EventoId { get; set; }

    public bool Activa => Token is not null;
    public bool EsAdmin => Rol == "1";

    public void Cargar() => Poner(js.Invoke<string?>("sessionStorage.getItem", Clave), guardar: false);

    public void Iniciar(string token) => Poner(token, guardar: true);

    public void Cerrar() => Poner(null, guardar: true);

    void Poner(string? token, bool guardar)
    {
        var d = token is null ? null : Leer(token);
        if (d is null) token = null;
        Token = token;
        (Nombre, Rol) = d ?? ("", "");
        if (guardar)
        {
            if (token is null) js.InvokeVoid("sessionStorage.removeItem", Clave);
            else js.InvokeVoid("sessionStorage.setItem", Clave, token);
        }
        Cambio?.Invoke();
    }

    /// <summary>Nombre y rol del JWT, o null si está mal formado o vencido.</summary>
    public static (string Nombre, string Rol)? Leer(string jwt, DateTimeOffset? ahora = null)
    {
        try
        {
            var p = jwt.Split('.');
            if (p.Length != 3) return null;
            var b64 = p[1].Replace('-', '+').Replace('_', '/');
            b64 = b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '=');
            using var doc = JsonDocument.Parse(Convert.FromBase64String(b64));
            var r = doc.RootElement;
            if (r.TryGetProperty("exp", out var exp) &&
                DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()) <= (ahora ?? DateTimeOffset.UtcNow)) return null;
            return (Texto(r, "unique_name", "name", ClaimNombre), Texto(r, "role", ClaimRol));
        }
        catch { return null; }
    }

    static string Texto(JsonElement r, params string[] claves)
    {
        foreach (var c in claves)
            if (r.TryGetProperty(c, out var v))
                return v.ValueKind == JsonValueKind.Array ? v.EnumerateArray().FirstOrDefault().ToString() : v.ToString();
        return "";
    }
}

/// <summary>Agrega el Bearer. Ante un 401 (salvo en el login) cierra la sesión y la UI vuelve al login.</summary>
public class AuthHandler(Sesion sesion) : DelegatingHandler(new HttpClientHandler())
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage q, CancellationToken ct)
    {
        if (sesion.Token is { } t) q.Headers.Authorization = new("Bearer", t);
        var r = await base.SendAsync(q, ct);
        if (r.StatusCode == HttpStatusCode.Unauthorized && q.RequestUri?.AbsolutePath.EndsWith("auth/login") == false)
            sesion.Cerrar();
        return r;
    }
}
