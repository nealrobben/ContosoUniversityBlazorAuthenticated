using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using System.Globalization;
using WebUINew.Client.Services;

namespace WebUINew.Client;

internal class Program
{
    internal static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.Services.AddMudServices();
        builder.Services.AddLocalization(opts => { opts.ResourcesPath = "Localization"; });

        builder.Services.AddScoped(sp => new HttpClient
        {
            BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
        });

        ClientDependencies.Register(builder.Services);

        var host = builder.Build();

        await SetCulture(host);

        await host.RunAsync();
    }

    private static async Task SetCulture(WebAssemblyHost host)
    {
        var clientSettingService = host.Services.GetRequiredService<ClientSettingService>();
        if (clientSettingService != null)
        {
            var preference = await clientSettingService.GetSettings();
            var culture = preference != null ? new CultureInfo(preference.LanguageCode) : new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }
    }
}