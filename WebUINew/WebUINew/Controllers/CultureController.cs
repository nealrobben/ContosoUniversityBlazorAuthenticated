using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace WebUINew.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
[Route("[controller]/[action]")]
public class CultureController : ControllerBase
{
    public IActionResult Set(string culture, string redirectUri)
    {
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

        return LocalRedirect(redirectUri);
    }
}
