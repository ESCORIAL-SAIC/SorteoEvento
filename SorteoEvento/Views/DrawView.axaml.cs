using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Text.Json;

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

    // ponytail: ausentes en JSON local por PC; si se sortea desde varias PCs, pasar a tabla en la API.
    static readonly string AusentesPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SorteoEvento", "ausentes.json");

    static Dictionary<int, HashSet<int>> LeerAusentes()
    {
        try { return JsonSerializer.Deserialize<Dictionary<int, HashSet<int>>>(File.ReadAllText(AusentesPath)) ?? new(); }
        catch { return new(); }
    }

    Asistente? _pendiente;
    Premio? _premio;

    private void Sortear_Click(object? s, RoutedEventArgs e)
    {
        if (_evento is null || PremioCombo.SelectedItem is not Premio premio)
        {
            Estado("Elegí un evento y un premio.");
            return;
        }
        _premio = premio;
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
        try
        {
            var all = LeerAusentes();
            if (!all.TryGetValue(_evento.Id, out var set)) all[_evento.Id] = set = new();
            set.Add(_pendiente.Id);
            Directory.CreateDirectory(Path.GetDirectoryName(AusentesPath)!);
            File.WriteAllText(AusentesPath, JsonSerializer.Serialize(all));
        }
        catch (Exception ex) { Estado(ex.Message); return; }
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
            var ganadores = (await Api.Sorteos()).Where(x => x.EventoId == _evento.Id.ToString()).Select(x => x.AsistenteId).ToHashSet();
            var excluidos = (await Api.NoParticipan(_evento.Id)).Select(n => n.Nombre.ToUpperInvariant()).ToHashSet();
            var ausentes = LeerAusentes().GetValueOrDefault(_evento.Id) ?? new();
            var candidatos = (await Api.Asistentes(_evento.Id))
                .Where(a => !ganadores.Contains(a.Id) && !ausentes.Contains(a.Id) && !excluidos.Contains((a.Nombre ?? "").Trim().ToUpperInvariant()))
                .ToList();
            if (candidatos.Count == 0) { Estado("No quedan asistentes presentes."); return; }

            var g = candidatos[Random.Shared.Next(candidatos.Count)];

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
