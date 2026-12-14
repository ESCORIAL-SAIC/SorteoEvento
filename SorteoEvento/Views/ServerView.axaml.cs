using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SorteoEvento.Views;

public partial class ServerView : UserControl
{
    public event Action? Guardado;

    public ServerView()
    {
        InitializeComponent();
        UrlBox.Text = Settings.Url;
    }

    private async void Guardar_Click(object? s, RoutedEventArgs e)
    {
        GuardarButton.IsEnabled = false;
        EstadoLabel.Foreground = Brushes.Gray;
        EstadoLabel.Text = "Probando conexión...";
        var url = (UrlBox.Text ?? "").Trim();
        var error = await Settings.Probar(url);
        GuardarButton.IsEnabled = true;
        if (error is not null)
        {
            EstadoLabel.Foreground = Brushes.Firebrick;
            EstadoLabel.Text = error;
            return;
        }
        Settings.Guardar(url);
        Settings.Token(null);
        EstadoLabel.Foreground = Brushes.SeaGreen;
        EstadoLabel.Text = "Conectado y guardado.";
        Guardado?.Invoke();
    }
}
