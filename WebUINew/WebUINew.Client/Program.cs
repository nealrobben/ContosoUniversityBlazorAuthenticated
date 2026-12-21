using MudBlazor.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace WebUINew.Client;

internal class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.Services.AddMudServices();

        await builder.Build().RunAsync();
    }
}
