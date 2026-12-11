using System.Text.Json;

namespace SorteoEvento;

public static class Settings
{
    const string Default = "http://app.escorial.com.ar:50000";
    public static readonly string ArchivoConfig = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SorteoEvento", "config.json");

    public static HttpClient Client { get; private set; } = new();
    public static string Url { get; private set; } = Default;
    public static bool Configurado { get; private set; }
    // "claro" | "oscuro" | "" (= tema del sistema)
    public static string Tema { get; private set; } = "";

    static Settings()
    {
        try
        {
            if (File.Exists(ArchivoConfig) &&
                JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(ArchivoConfig)) is { } d &&
                d.TryGetValue("url", out var u) && Uri.TryCreate(u, UriKind.Absolute, out _))
            {
                Url = u;
                Configurado = true;
                Tema = d.GetValueOrDefault("tema", "");
            }
        }
        catch { /* config corrupta: se vuelve a pedir */ }
        Client = Crear(Url);
    }

    static HttpClient Crear(string url) =>
        new() { BaseAddress = new Uri(url.TrimEnd('/') + "/"), Timeout = TimeSpan.FromSeconds(15) };

    public static async Task<string?> Probar(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || (u.Scheme != "http" && u.Scheme != "https"))
            return "URL inválida. Ejemplo: http://servidor:50000";
        try
        {
            using var c = Crear(url);
            using var r = await c.GetAsync("api/evento");
            // 404 = API sin eventos cargados, igual responde
            return r.IsSuccessStatusCode || r.StatusCode == System.Net.HttpStatusCode.NotFound
                ? null : $"El servidor respondió {(int)r.StatusCode}.";
        }
        catch (Exception ex) { return "No se pudo conectar: " + ex.Message; }
    }

    public static void Guardar(string url)
    {
        url = url.Trim().TrimEnd('/');
        Url = url;
        Configurado = true;
        Client = Crear(url);
        Escribir();
    }

    public static void GuardarTema(string tema)
    {
        Tema = tema;
        if (Configurado) Escribir();
    }

    static void Escribir()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ArchivoConfig)!);
        File.WriteAllText(ArchivoConfig, JsonSerializer.Serialize(new { url = Url, tema = Tema }));
    }
}
