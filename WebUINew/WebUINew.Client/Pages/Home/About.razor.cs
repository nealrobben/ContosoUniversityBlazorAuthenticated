using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using System.Net.Http.Json;
using WebUINew.Client.ViewModels.Home;

namespace WebUINew.Client.Pages.Home;

public partial class About
{
    private AboutInfoVM aboutInfo;

    [Inject]
    public HttpClient Http { get; set; }

    [Inject]
    public IStringLocalizer<About> Localizer { get; set; }

    public List<ChartSeries<double>> Series { get; set; } = [];
    public string[] XAxisLabels { get; set; } = [];

    protected override async Task OnInitializedAsync()
    {
        var aboutInfoDto = await Http.GetFromJsonAsync<AboutInfoVM>("/api/about");

        aboutInfo = new AboutInfoVM
        {
            Items = aboutInfoDto.Items.Select(x => new EnrollmentDateGroupVM
            {
                EnrollmentDate = x.EnrollmentDate,
                StudentCount = x.StudentCount
            }).ToList()
        };

        XAxisLabels = aboutInfo.Items.Select(x => x.EnrollmentDate.Value.ToShortDateString()).ToArray();
        var chartSeries = new ChartSeries<double>() { Name = "Students", Data = aboutInfo.Items.Select(x => (double)x.StudentCount).ToArray() };
        Series = [chartSeries];
    }
}