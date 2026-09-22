using SorteoEvento.Models;

namespace SorteoEvento.Views;

public partial class DrawView
{
    private static readonly List<string?> Ganadores = new();
    public DrawView()
    {
        InitializeComponent();
        //if (Ganadores.Count == 0)
        //{
        //    CargarGanadores();
        //}
    }
    private static async void CargarGanadores()
    {
        var gan = await Asistente.ObtenerGanadores(Settings.SharedClient);
        foreach (var item in gan)
        {
            Ganadores.Add(item?.nombre);
        }
    }
    private async void SortearButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(PremioEntry.Text))
        {
            await DisplayAlert("Error", "No se puede dejar vacío el campo de premio", "OK");
            return;
        }
        NombreGanadorLabel.Text = string.Empty;
        CodigoGanadorLabel.Text = string.Empty;
        var asistentes = await Asistente.ObtenerAsistentes(Settings.SharedClient);
        asistentes = asistentes.Where(a => a != null && !Settings.NoParticipaSorteo.Contains(a.nombre)).ToList();
        if (Ganadores.Count == asistentes.Count)
        {
            await DisplayAlert("Sorteo Completo", "Todos los asistentes han ganado", "OK");
            return;
        }
        var idMax = asistentes.Max(x => x.id);
        var idMin = asistentes.Min(x => x.id);
        Asistente ganador;
        do
        {
            var random = new Random();
            var numeroAleatorio = random.Next(idMin, idMax + 1);
            ganador = asistentes.FirstOrDefault(x => x.id.Equals(numeroAleatorio));
        } while (ganador != null && (EsGanadorNoValido(ganador)));
        Ganadores.Add(ganador?.nombre);
        if (ganador == null) return;
        var sorteo = new Sorteo()
        {
            asistente_id = ganador.id,
            evento_id = Settings.EventoId,
            premio = PremioEntry.Text
        };
        GanadorLabel.IsVisible = true;
        await AnimarGanador();
        NombreGanadorLabel.IsVisible = false;
        CodigoGanadorLabel.IsVisible = false;
        NombreGanadorLabel.Text = ganador.nombre;
        CodigoGanadorLabel.Text = ganador.codigo;
        await AnimarNombre(CodigoGanadorLabel);
        await AnimarNombre(NombreGanadorLabel);
        await Sorteo.InsertarSorteo(sorteo, Settings.SharedClient);
    }
    private static bool EsGanadorNoValido(Asistente ganador)
    {
        if (ganador.nombre == null || !Settings.NoParticipaSorteo.Contains(ganador.nombre))
            return Ganadores.Contains(ganador.nombre);
        if (!Ganadores.Contains(ganador.nombre))
        {
            Ganadores.Add(ganador.nombre);
        }
        return true;
    }
    private async Task AnimarGanador()
    {
        await GanadorLabel.ScaleTo(1.4, 600);
        await Task.Delay(1500);
        await GanadorLabel.ScaleTo(1, 600);
    }
    private static async Task AnimarNombre(VisualElement control)
    {
        await control.ScaleTo(0, 0);
        control.IsVisible = true;
        await control.ScaleTo(1, 1000);
    }
}