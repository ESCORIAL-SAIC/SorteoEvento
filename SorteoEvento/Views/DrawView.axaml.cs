using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SorteoEvento.Views;

public partial class DrawView : UserControl
{
    Evento? _evento;

    public DrawView() => InitializeComponent();

    public void Estado(string msg) => EstadoLabel.Text = msg;

    public async Task Cargar(Evento ev)
    {
        _evento = ev;
        Estado("");
        NombreLabel.Text = CodigoLabel.Text = "";
        GanadorLabel.IsVisible = false;
        try
        {
            PremioCombo.ItemsSource = (await Api.Premios(ev.Id, true)).Where(p => p.Disponibles > 0).ToList();
            PremioCombo.SelectedIndex = PremioCombo.ItemCount > 0 ? 0 : -1;
        }
        catch (Exception ex) { Estado(ex.Message); }
    }

    private async void Sortear_Click(object? s, RoutedEventArgs e)
    {
        if (_evento is null || PremioCombo.SelectedItem is not Premio premio)
        {
            Estado("Elegí un evento y un premio.");
            return;
        }
        SortearButton.IsEnabled = false;
        try
        {
            Estado("");
            NombreLabel.Text = CodigoLabel.Text = "";
            var ganadores = (await Api.Sorteos()).Where(x => x.EventoId == _evento.Id.ToString()).Select(x => x.AsistenteId).ToHashSet();
            var excluidos = (await Api.NoParticipan(_evento.Id)).Select(n => n.Nombre.ToUpperInvariant()).ToHashSet();
            var candidatos = (await Api.Asistentes(_evento.Id))
                .Where(a => !ganadores.Contains(a.Id) && !excluidos.Contains((a.Nombre ?? "").Trim().ToUpperInvariant()))
                .ToList();
            if (candidatos.Count == 0) { Estado("Todos los asistentes ya ganaron."); return; }

            var g = candidatos[Random.Shared.Next(candidatos.Count)];
            await Api.GuardarSorteo(new Sorteo { AsistenteId = g.Id, EventoId = _evento.Id.ToString(), PremioId = premio.Id, Premio = premio.Descripcion });

            GanadorLabel.IsVisible = true;
            await Escalar(GanadorLabel, 1, 1.4, 600);
            await Task.Delay(1500);
            await Escalar(GanadorLabel, 1.4, 1, 600);
            CodigoLabel.Text = g.Codigo;
            await Escalar(CodigoLabel, 0, 1, 1000);
            NombreLabel.Text = g.Nombre;
            await Escalar(NombreLabel, 0, 1, 1000);
            await Cargar(_evento);
        }
        catch (Exception ex) { Estado(ex.Message); }
        finally { SortearButton.IsEnabled = true; }
    }

    private static async Task Escalar(Control c, double desde, double hasta, int ms)
    {
        const int paso = 16;
        for (var t = 0; t <= ms; t += paso)
        {
            var k = desde + (hasta - desde) * t / ms;
            c.RenderTransform = new ScaleTransform(k, k);
            await Task.Delay(paso);
        }
        c.RenderTransform = new ScaleTransform(hasta, hasta);
    }
}
