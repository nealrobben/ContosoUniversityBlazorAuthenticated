using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.ViewModels.Courses;

namespace WebUINew.Client.Pages.Courses;

public partial class CourseDetails
{
    [Inject]
    public IStringLocalizer<CourseDetails> Localizer { get; set; }

    [Inject]
    public ICourseService CourseService { get; set; }

    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; }

    [Parameter]
    public int CourseId { get; set; }

    public CourseDetailVM Course { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        var courseDto = await CourseService.GetAsync(CourseId.ToString());
        Course = CourseViewModelMapper.ToViewModel(courseDto);
    }

    public void Close()
    {
        MudDialog.Cancel();
    }
}