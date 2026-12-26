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

public partial class CourseCreate
{
    [Inject]
    public IStringLocalizer<CourseCreate> Localizer { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    [Inject]
    public ICourseService CourseService { get; set; }

    public DepartmentsLookupVM DepartmentsLookup { get; set; }

    public bool ErrorVisible { get; set; }

    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; }

    public CreateCourseInputModel CreateCourseInputModel { get; set; } = new();

    private CustomValidation _customValidation;

    protected override async Task OnInitializedAsync()
    {
        var departmentsLookup = await DepartmentService.GetLookupAsync();
        DepartmentsLookup = DepartmentViewModelMapper.ToViewModel(departmentsLookup);

        CreateCourseInputModel.DepartmentID = DepartmentsLookup.Departments[0].DepartmentId;
        StateHasChanged();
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
                await CourseService.CreateAsync(new CreateCourseDto(CreateCourseInputModel.CourseID, CreateCourseInputModel.Title, CreateCourseInputModel.Credits, CreateCourseInputModel.DepartmentID));

                CreateCourseInputModel = new CreateCourseInputModel();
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