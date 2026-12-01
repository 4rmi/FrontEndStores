using FrontEndStore;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FrontEndStore.Services;
using FrontEndStore.Models;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure the HttpClient for the EquipoService with URL The base address of the API
builder.Services.AddScoped(sp => new HttpClient
{
        BaseAddress = new Uri("https://localhost:7024/")
});

// Registrar el servicio
builder.Services.AddScoped<EquipoService>();
builder.Services.AddScoped<TipoEquipoService>();
builder.Services.AddScoped<MarcaService>();
builder.Services.AddScoped<PlazaService>();
builder.Services.AddScoped<IngenieroService>();

await builder.Build().RunAsync();
