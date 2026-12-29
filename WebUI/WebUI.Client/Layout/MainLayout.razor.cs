using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUI.Client.Services;
using WebUI.Client.Settings;

namespace WebUI.Client.Layout;

public partial class MainLayout
{
    [Inject]
    public ClientSettingService ClientSettingService { get; set; }

    [Inject]
    public IStringLocalizer<MainLayout> Localizer { get; set; }

    private bool _drawerOpen = true;
    private MudTheme _currentTheme = Themes.DefaultTheme;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _currentTheme = await ClientSettingService.GetCurrentThemeAsync();
            StateHasChanged();
        }
    }

    private void DrawerToggle()
    {
        _drawerOpen = !_drawerOpen;
    }

    private async Task ToggleDarkMode()
    {
        bool isDarkMode = await ClientSettingService.ToggleDarkModeAsync();
        _currentTheme = isDarkMode
            ? Themes.DefaultTheme : Themes.DarkTheme;
    }
}