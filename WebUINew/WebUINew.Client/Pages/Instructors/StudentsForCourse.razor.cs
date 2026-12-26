using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.ViewModels.Students;

namespace WebUINew.Client.Pages.Instructors;

public partial class StudentsForCourse
{
    [Inject]
    public IStringLocalizer<Instructors> Localizer { get; set; }

    [Inject]
    public IStudentService StudentService { get; set; }

    [Parameter]
    public int? SelectedCourseId { get; set; }

    public StudentsForCourseVM StudentsForCourseVM { get; set; } = new();

    protected override async Task OnParametersSetAsync()
    {
        if (SelectedCourseId != null)
        {
            var studentsForCourseDto = await StudentService.GetStudentsForCourse(SelectedCourseId.ToString());
            StudentsForCourseVM = StudentViewModelMapper.ToViewModel(studentsForCourseDto);
        }
    }
}