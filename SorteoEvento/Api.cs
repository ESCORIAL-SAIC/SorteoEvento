using System.Net;
using System.Net.Http.Json;

namespace SorteoEvento;

public class Evento
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = "";
    public string Ubicacion { get; set; } = "";
    public DateOnly Fecha { get; set; }
    public override string ToString() => Descripcion;
}

public class Asistente
{
    public int Id { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
}

public class Premio
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public string Descripcion { get; set; } = "";
    public int Cantidad { get; set; } = 1;
    public bool Activo { get; set; } = true;
    public int Disponibles { get; set; }
    public override string ToString() => $"{Descripcion} (quedan {Disponibles}/{Cantidad}){(Activo ? "" : " [inactivo]")}";
}

public class NoParticipa
{
    public int Id { get; set; }
    public int EventoId { get; set; }
    public string Nombre { get; set; } = "";
    public override string ToString() => Nombre;
}

public class Sorteo
{
    public int Id { get; set; }
    public int AsistenteId { get; set; }
    public string EventoId { get; set; } = "";
    public int? PremioId { get; set; }
    public int NumeroAsignado { get; set; }
    public string Premio { get; set; } = "";
}

public record Candidato(int Id, string? Codigo, string? Nombre);

public static class Api
{
    // Lo asigna el host: Settings (escritorio) o Program (web).
    public static HttpClient Cliente { get; set; } = null!;
    static HttpClient C => Cliente;

    static async Task<List<T>> Lista<T>(string url)
    {
        var r = await C.GetAsync(url);
        if (r.StatusCode == HttpStatusCode.NotFound) return [];
        await Ok(r);
        return await r.Content.ReadFromJsonAsync<List<T>>() ?? [];
    }

    static async Task Ok(HttpResponseMessage r)
    {
        if (r.IsSuccessStatusCode) return;
        var msg = await r.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(msg))
            msg = r.StatusCode switch
            {
                HttpStatusCode.Forbidden => "Sin permiso (requiere Administrador).",
                HttpStatusCode.TooManyRequests => "Demasiados intentos, esperá un minuto.",
                HttpStatusCode.ServiceUnavailable => "La autenticación no está configurada en el servidor.",
                _ => r.ReasonPhrase,
            };
        throw new Exception(msg!.Trim('"'));
    }

    /// <summary>Devuelve el JWT; guardarlo y mandarlo como Bearer es cosa del host.</summary>
    public static async Task<string> Login(string usuario, string clave)
    {
        var r = await C.PostAsJsonAsync("api/auth/login", new { usuario, clave });
        await Ok(r);
        return (await r.Content.ReadFromJsonAsync<Dictionary<string, string>>())!["token"];
    }

    public static async Task<Candidato?> Sortear(int eventoId, int premioId, List<int> excluirIds)
    {
        var r = await C.PostAsJsonAsync("api/sorteo/sortear", new { eventoId, premioId, excluirIds });
        if (r.StatusCode == HttpStatusCode.NotFound) return null;
        await Ok(r);
        return await r.Content.ReadFromJsonAsync<Candidato>();
    }

    public static Task<List<Evento>> Eventos() => Lista<Evento>("api/evento");
    public static async Task<Evento> CrearEvento(Evento e)
    {
        var r = await C.PostAsJsonAsync("api/evento", e);
        await Ok(r);
        return (await r.Content.ReadFromJsonAsync<Evento>())!;
    }
    public static Task<List<Asistente>> Asistentes(int eventoId) => Lista<Asistente>($"api/evento/{eventoId}/asistentes");
    public static Task<List<Sorteo>> Sorteos() => Lista<Sorteo>("api/sorteo");
    public static Task<List<Premio>> Premios(int eventoId, bool soloActivos = false) =>
        Lista<Premio>($"api/premio?eventoId={eventoId}&soloActivos={soloActivos}");
    public static Task<List<NoParticipa>> NoParticipan(int eventoId) => Lista<NoParticipa>($"api/noparticipa?eventoId={eventoId}");

    public static async Task GuardarSorteo(Sorteo s) => await Ok(await C.PostAsJsonAsync("api/sorteo", s));

    public static async Task GuardarPremio(Premio p) =>
        await Ok(p.Id == 0 ? await C.PostAsJsonAsync("api/premio", p) : await C.PutAsJsonAsync($"api/premio/{p.Id}", p));
    public static async Task BorrarPremio(int id) => await Ok(await C.DeleteAsync($"api/premio/{id}"));

    public static async Task GuardarNoParticipa(NoParticipa n) =>
        await Ok(n.Id == 0 ? await C.PostAsJsonAsync("api/noparticipa", n) : await C.PutAsJsonAsync($"api/noparticipa/{n.Id}", n));
    public static async Task BorrarNoParticipa(int id) => await Ok(await C.DeleteAsync($"api/noparticipa/{id}"));
}
