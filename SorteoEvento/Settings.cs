namespace SorteoEvento;
public abstract class Settings
{
    public const int EventoId = 5;
    private static string? _apiUrl = "http://app.escorial.com.ar";
    private static string? _apiPort = "50000";
    public static string? UrlAsistente = "api/eventos/asistente";
    public static string? UrlSorteoPost = "api/desuso/eventos/sorteo/guardar";
    public static string? UrlSorteoGet = "api/eventos/sorteos";
    public static string? UrlSorteoGetId = "api/eventos/sorteos/{idAsistente}";
    public static List<string?> NoParticipaSorteo = new List<string?>()
    {
        "JUAN PABLO SILVANI",
        "AGUSTIN DONAMARI",
        "RUBEN JORGE CASTRO",
        "SILVIA CRISTINA CARBONELL",
        "JORGE ENRIQUE VITURRO",
        "NOEMI CARMEN CARBONELL",
        "DAMIAN DARIO MOSCATELLI",
        "GABRIEL GUZMAN",
        "ANDRES UBEIRA",
        "CLAUDIO CARANZZI",
        "LUCIO NICOLAS MORONI",
        "JUAN TAURASI",
        "NICOLAS ANIBAL KRECUL",
        "BRUNO FRANCISCO PASSAGLIA"
    };
    public static readonly HttpClient SharedClient = new()
    {
        BaseAddress = new Uri($"{_apiUrl}:{_apiPort}"),
    };
}