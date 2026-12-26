using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MudBlazor;
using System.Text.Json;
using WebUINew.Client.Dtos.Courses;
using WebUINew.Client.Extensions;
using WebUINew.Client.InputModels.Courses;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.Shared;
using WebUINew.Client.ViewModels.Departments;

namespace WebUINew.Client.Pages.Courses;

public partial class CourseEdit
{
    [Parameter]
    public int CourseId { get; set; }

    [Inject]
    public ICourseService CourseService { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    [Inject]
    IStringLocalizer<CourseEdit> Localizer { get; set; }

    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; }

    private CustomValidation _customValidation;

    public bool ErrorVisible { get; set; }

    public UpdateCourseInputModel UpdateCourseInputModel { get; set; } = new();
    public DepartmentsLookupVM DepartmentsLookup { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var departmentsLookup = await DepartmentService.GetLookupAsync();
        DepartmentsLookup = DepartmentViewModelMapper.ToViewModel(departmentsLookup);
    }

    protected override async Task OnParametersSetAsync()
    {
        var course = await CourseService.GetAsync(CourseId.ToString());

        UpdateCourseInputModel.CourseID = course.CourseId;
        UpdateCourseInputModel.Credits = course.Credits;
        UpdateCourseInputModel.DepartmentID = course.DepartmentId;
        UpdateCourseInputModel.Title = course.Title;
    }

    public async Task FormSubmitted(EditContext editContext)
    {
        _customValidation.ClearErrors();
        ErrorVisible = false;
        bool formIsValid = editContext.Validate();

        if (formIsValid)
        {
            try
            {
                await CourseService.UpdateAsync(new UpdateCourseDto(UpdateCourseInputModel.CourseID, UpdateCourseInputModel.Title, UpdateCourseInputModel.Credits, UpdateCourseInputModel.DepartmentID));
                MudDialog.Close(DialogResult.Ok(true));
            }
            catch (ApiException ex)
            {
                var problemDetails = JsonSerializer.Deserialize<ValidationProblemDetails>(ex.Response);

                if (problemDetails != null)
                {
                    _customValidation.DisplayErrors(problemDetails.Errors);
                }
            }
            catch (System.Exception)
            {
                ErrorVisible = true;
            }
        }
    }

    public void Cancel()
    {
        MudDialog.Cancel();
    }
}