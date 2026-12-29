using Microsoft.AspNetCore.Components;
using System.Globalization;
using WebUINew.Client.Services;

namespace WebUINew.Client.Shared;

public partial class CultureSelector
{
    [Inject]
    public NavigationManager Nav { get; set; }

    [Inject]
    public ClientSettingService ClientPreferenceService { get; set; }

    private readonly CultureInfo[] _supportedCultures =
    [
        new("en-US"),
        new("nl-NL"),
    ];

    private async Task ChangeLanguageAsync(CultureInfo culture)
    {
        if (CultureInfo.CurrentCulture != culture)
        {
            await ClientPreferenceService.SetCulture(culture.Name);
            var redirectUri = new Uri(Nav.Uri).PathAndQuery;
            Nav.NavigateTo($"api/Culture/Set?culture={culture.Name}&redirectUri={Uri.EscapeDataString(redirectUri)}", forceLoad: true);
        }
    }
}