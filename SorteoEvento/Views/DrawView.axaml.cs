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
        _pendiente = null;
        _excluir.Clear();
        Decidiendo(false);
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

    readonly List<int> _excluir = [];

    Candidato? _pendiente;
    Premio? _premio;

    private void Sortear_Click(object? s, RoutedEventArgs e)
    {
        if (_evento is null || PremioCombo.SelectedItem is not Premio premio)
        {
            Estado("Elegí un evento y un premio.");
            return;
        }
        _premio = premio;
        _excluir.Clear();
        Sortear();
    }

    void Decidiendo(bool si)
    {
        SortearButton.IsVisible = !si;
        PremioCombo.IsEnabled = !si;
        PresenteButton.IsVisible = AusenteButton.IsVisible = si;
    }

    private async void Presente_Click(object? s, RoutedEventArgs e)
    {
        if (_evento is null || _pendiente is null || _premio is null) return;
        try
        {
            await Api.GuardarSorteo(new Sorteo { AsistenteId = _pendiente.Id, EventoId = _evento.Id.ToString(), PremioId = _premio.Id, Premio = _premio.Descripcion });
            _pendiente = null;
            Decidiendo(false);
            await Cargar(_evento);
        }
        catch (Exception ex) { Estado(ex.Message); }
    }

    private void Ausente_Click(object? s, RoutedEventArgs e)
    {
        if (_evento is null || _pendiente is null) return;
        _excluir.Add(_pendiente.Id);
        _pendiente = null;
        Sortear();
    }

    private async void Sortear()
    {
        if (_evento is null || _premio is null) return;
        SortearButton.IsEnabled = false;
        try
        {
            Estado("");
            Decidiendo(false);
            NombreLabel.Text = CodigoLabel.Text = "";
            GanadorLabel.IsVisible = false;
            var g = await Api.Sortear(_evento.Id, _premio.Id, _excluir);
            if (g is null) { Estado("No quedan asistentes presentes."); return; }

            GanadorLabel.IsVisible = true;
            await Escalar(GanadorLabel, 1, 1.4, 600);
            await Task.Delay(1500);
            await Escalar(GanadorLabel, 1.4, 1, 600);
            CodigoLabel.Text = g.Codigo;
            await Escalar(CodigoLabel, 0, 1, 1000);
            NombreLabel.Text = g.Nombre;
            await Escalar(NombreLabel, 0, 1, 1000);
            _pendiente = g;
            Decidiendo(true);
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
