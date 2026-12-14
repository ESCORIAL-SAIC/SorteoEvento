using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SorteoEvento;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        TemaSwitch.IsChecked = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
        Server.Guardado += async () => { await CargarEventos(); Tabs.SelectedIndex = 0; };
        Config.EventoCreado += async ev =>
        {
            await CargarEventos();
            EventoCombo.SelectedItem = (EventoCombo.ItemsSource as List<Evento>)?.FirstOrDefault(x => x.Id == ev.Id);
            Tabs.SelectedIndex = 0;
        };
        Settings.SesionVencida += () => Avalonia.Threading.Dispatcher.UIThread.Post(async () =>
        {
            Settings.Token(null);
            if (await new LoginWindow().ShowDialog<bool>(this)) await CargarEventos(); else Close();
        });
        Loaded += async (_, _) =>
        {
            Accesos.CrearSiFalta();
            if (!await new LoginWindow().ShowDialog<bool>(this)) { Close(); return; }
            await CargarEventos();
        };
    }

    private async Task CargarEventos()
    {
        try
        {
            EventoCombo.ItemsSource = await Api.Eventos();
            EventoCombo.SelectedIndex = EventoCombo.ItemCount - 1;
        }
        catch (Exception ex) { Draw.Estado(ex.Message); }
    }

    // ponytail: el tema se guarda solo si ya hay servidor configurado.
    private void Tema_Changed(object? s, RoutedEventArgs e)
    {
        var oscuro = TemaSwitch.IsChecked == true;
        Avalonia.Application.Current!.RequestedThemeVariant =
            oscuro ? Avalonia.Styling.ThemeVariant.Dark : Avalonia.Styling.ThemeVariant.Light;
        Settings.GuardarTema(oscuro ? "oscuro" : "claro");
    }

    private async void EventoCombo_Changed(object? s, SelectionChangedEventArgs e)
    {
        if (EventoCombo.SelectedItem is not Evento ev) return;
        await Draw.Cargar(ev);
        await Config.Cargar(ev);
    }
}
