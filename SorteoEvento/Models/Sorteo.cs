using System.Collections.ObjectModel;
using System.Net.Http.Json;
using Newtonsoft.Json.Linq;

namespace SorteoEvento.Models;

internal class Sorteo
{
    public int id { get; set; }
    public int asistente_id { get; set; }
    public Nullable<int> evento_id { get; set; }
    public string premio { get; set; }
    public static async Task<ObservableCollection<Sorteo?>> ObtenerSorteos(HttpClient httpClient)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<ObservableCollection<Sorteo?>>(Settings.UrlSorteoGet);
            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
    public static async Task<Sorteo?> ObtenerSorteo(string idAsistente, HttpClient httpClient)
    {
        try
        {
            var response = await httpClient.GetFromJsonAsync<Sorteo?>(Settings.UrlSorteoGetId.Replace("{idAsistente}", idAsistente));
            return response;
        }
        catch (Exception)
        {
            throw;
        }
    }
    public static async Task<Sorteo?> InsertarSorteo(Sorteo? datos, HttpClient httpClient)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync(Settings.UrlSorteoPost, datos);
            if (response.IsSuccessStatusCode)
            {
                var contenidoRespuesta = await response.Content.ReadAsStringAsync();
                var jsonObj = JObject.Parse(contenidoRespuesta);
                var data = jsonObj["Data"]?.ToObject<Sorteo>();
                return data;
            }
            else
            {
                throw new Exception("Error serializando datos.");
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
}