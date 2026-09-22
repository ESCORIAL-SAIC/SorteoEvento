using Newtonsoft.Json.Linq;
using System.Net.Http.Json;

namespace SorteoEvento.Models
{
    public class Asistente
    {
        public int id { get; set; }
        public string? codigo { get; set; }
        public string? nombre { get; set; }
        public int? evento_id { get; set; }
        public DateTime? hora_ingreso { get; set; }

        public static async Task<Asistente?> ObtenerAsistente(string dni, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetFromJsonAsync<Asistente>($"api/eventos/asistente/{dni}");
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static async Task<List<Asistente?>> ObtenerAsistentes(HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetFromJsonAsync<List<Asistente?>>($"api/eventos/asistente/lista");
                response = response.Where(asistente => asistente.evento_id == Settings.EventoId).ToList();
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static async Task<List<Asistente?>> ObtenerGanadores(HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.GetFromJsonAsync<List<Asistente?>>($"api/eventos/asistente/ganadores");
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static async Task<Asistente?> InsertarAsistente(Asistente? datos, HttpClient httpClient)
        {
            try
            {
                var response = await httpClient.PostAsJsonAsync(Settings.UrlAsistente, datos);
                if (response.IsSuccessStatusCode)
                {
                    var contenidoRespuesta = await response.Content.ReadAsStringAsync();
                    var jsonObj = JObject.Parse(contenidoRespuesta);
                    var muestreo = jsonObj["Data"]?.ToObject<Asistente>();
                    return muestreo;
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
}
