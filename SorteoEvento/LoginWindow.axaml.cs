using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SorteoEvento;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        UrlBox.Text = Settings.Url;
        UrlBox.IsVisible = !Settings.Configurado;
    }

    private async void Ingresar_Click(object? s, RoutedEventArgs e)
    {
        IngresarButton.IsEnabled = false;
        ErrorLabel.Text = "";
        try
        {
            if (!Settings.Configurado)
            {
                var url = (UrlBox.Text ?? "").Trim();
                var err = await Settings.Probar(url);
                if (err is not null) { ErrorLabel.Text = err; return; }
                Settings.Guardar(url);
            }
            Settings.Token(await Api.Login((UsuarioBox.Text ?? "").Trim(), ClaveBox.Text ?? ""));
            ClaveBox.Text = "";
            Close(true);
        }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; }
        finally { IngresarButton.IsEnabled = true; }
    }
}
