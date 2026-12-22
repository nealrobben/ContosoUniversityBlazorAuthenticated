using MudBlazor.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace WebUINew.Client;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.Services.AddMudServices();
        builder.Services.AddLocalization(opts => { opts.ResourcesPath = "Localization"; });

        await builder.Build().RunAsync();
    }
}
