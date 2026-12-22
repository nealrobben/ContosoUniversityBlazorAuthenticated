using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUINew.Client.Settings;

namespace WebUINew.Client.Layout;

public partial class MainLayout
{
    //[Inject]
    //public ClientSettingService ClientSettingService { get; set; }

    [Inject]
    public IStringLocalizer<MainLayout> Localizer { get; set; }

    private bool _drawerOpen = true;
    private MudTheme _currentTheme;

    protected override async Task OnInitializedAsync()
    {
        //_currentTheme = await ClientSettingService.GetCurrentThemeAsync();
        _currentTheme = Themes.DefaultTheme;
    }

    private void DrawerToggle()
    {
        _drawerOpen = !_drawerOpen;
    }

    private async Task ToggleDarkMode()
    {
        //bool isDarkMode = await ClientSettingService.ToggleDarkModeAsync();
        //_currentTheme = isDarkMode
        //    ? Themes.DefaultTheme : Themes.DarkTheme;
        _currentTheme = Themes.DefaultTheme;
    }
}