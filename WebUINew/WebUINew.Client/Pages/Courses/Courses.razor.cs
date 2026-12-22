using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace WebUINew.Client.Pages.Courses;

public partial class Courses
{
    [Inject]
    public IStringLocalizer<Courses> Localizer { get; set; }
}
