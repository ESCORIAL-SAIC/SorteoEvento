using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SorteoEvento.Views;

public partial class ConfigView : UserControl
{
    Evento? _evento;

    public event Func<Evento, Task>? EventoCreado;

    public ConfigView()
    {
        InitializeComponent();
        EvFecha.SelectedDate = DateTimeOffset.Now;
    }

    private async void EventoCrear_Click(object? s, RoutedEventArgs e) => await Ejecutar(async () =>
    {
        if (string.IsNullOrWhiteSpace(EvDesc.Text) || EvFecha.SelectedDate is not { } f)
        { EstadoLabel.Text = "Faltan descripción o fecha."; return; }
        var ev = await Api.CrearEvento(new Evento
        {
            Descripcion = EvDesc.Text.Trim(),
            Ubicacion = EvUbic.Text?.Trim() ?? "",
            Fecha = DateOnly.FromDateTime(f.DateTime)
        });
        EvDesc.Text = EvUbic.Text = "";
        if (EventoCreado is not null) await EventoCreado(ev);
    });

    public async Task Cargar(Evento ev)
    {
        _evento = ev;
        await Ejecutar(RecargarTodo);
    }

    async Task RecargarTodo()
    {
        if (_evento is null) return;
        PremiosList.ItemsSource = await Api.Premios(_evento.Id);
        NoPartList.ItemsSource = await Api.NoParticipan(_evento.Id);
        PremioNuevo_Click(null, null!);
        NoPartNuevo_Click(null, null!);
    }

    async Task Ejecutar(Func<Task> accion)
    {
        try { EstadoLabel.Text = ""; await accion(); }
        catch (Exception ex) { EstadoLabel.Text = ex.Message; }
    }

    // Premios
    private void Premio_Selected(object? s, SelectionChangedEventArgs e)
    {
        if (PremiosList.SelectedItem is not Premio p) return;
        PremioDesc.Text = p.Descripcion;
        PremioCant.Value = p.Cantidad;
        PremioActivo.IsChecked = p.Activo;
    }

    private void PremioNuevo_Click(object? s, RoutedEventArgs e)
    {
        PremiosList.SelectedItem = null;
        PremioDesc.Text = "";
        PremioCant.Value = 1;
        PremioActivo.IsChecked = true;
    }

    private async void PremioGuardar_Click(object? s, RoutedEventArgs e) => await Ejecutar(async () =>
    {
        if (_evento is null || string.IsNullOrWhiteSpace(PremioDesc.Text)) { EstadoLabel.Text = "Falta la descripción."; return; }
        await Api.GuardarPremio(new Premio
        {
            Id = (PremiosList.SelectedItem as Premio)?.Id ?? 0,
            EventoId = _evento.Id,
            Descripcion = PremioDesc.Text.Trim(),
            Cantidad = (int)(PremioCant.Value ?? 1),
            Activo = PremioActivo.IsChecked ?? true
        });
        await RecargarTodo();
    });

    private async void PremioEliminar_Click(object? s, RoutedEventArgs e) => await Ejecutar(async () =>
    {
        if (PremiosList.SelectedItem is not Premio p) return;
        await Api.BorrarPremio(p.Id); // si ya se sorteó, la API lo da de baja (inactivo)
        await RecargarTodo();
    });

    // No participan
    private void NoPart_Selected(object? s, SelectionChangedEventArgs e)
    {
        if (NoPartList.SelectedItem is NoParticipa n) NoPartNombre.Text = n.Nombre;
    }

    private void NoPartNuevo_Click(object? s, RoutedEventArgs e)
    {
        NoPartList.SelectedItem = null;
        NoPartNombre.Text = "";
    }

    private async void NoPartGuardar_Click(object? s, RoutedEventArgs e) => await Ejecutar(async () =>
    {
        if (_evento is null || string.IsNullOrWhiteSpace(NoPartNombre.Text)) { EstadoLabel.Text = "Falta el nombre."; return; }
        await Api.GuardarNoParticipa(new NoParticipa
        {
            Id = (NoPartList.SelectedItem as NoParticipa)?.Id ?? 0,
            EventoId = _evento.Id,
            Nombre = NoPartNombre.Text.Trim()
        });
        await RecargarTodo();
    });

    private async void NoPartEliminar_Click(object? s, RoutedEventArgs e) => await Ejecutar(async () =>
    {
        if (NoPartList.SelectedItem is not NoParticipa n) return;
        await Api.BorrarNoParticipa(n.Id);
        await RecargarTodo();
    });
}
