using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using PrimeServiceNepal.Models;
using PrimeServiceNepal.Web;

// Start of the web version. The same RentalCompany class as in the console app,
// but with a BrowserStore instead of a JSON file on disk.

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton(sp => new BrowserStore((IJSInProcessRuntime)sp.GetRequiredService<IJSRuntime>()));
builder.Services.AddSingleton(sp => new RentalCompany(sp.GetRequiredService<BrowserStore>()));

await builder.Build().RunAsync();
