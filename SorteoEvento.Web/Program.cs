using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using SorteoEvento;
using SorteoEvento.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton(sp => new Sesion((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));

var host = builder.Build();
var sesion = host.Services.GetRequiredService<Sesion>();
sesion.Cargar();

// La API vive en la raíz del mismo host (/api), no bajo /sorteo.
Api.Cliente = new HttpClient(new AuthHandler(sesion))
{
    BaseAddress = new Uri(new Uri(builder.HostEnvironment.BaseAddress), "/"),
    Timeout = TimeSpan.FromSeconds(15),
};

await host.RunAsync();
