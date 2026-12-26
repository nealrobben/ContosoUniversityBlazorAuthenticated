using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MudBlazor;
using System.Text.Json;
using WebUINew.Client.Dtos.Departments;
using WebUINew.Client.Extensions;
using WebUINew.Client.InputModels.Departments;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.Shared;
using WebUINew.Client.ViewModels.Instructors;

namespace WebUINew.Client.Pages.Departments;

public partial class DepartmentCreate
{
    [Inject]
    IDepartmentService DepartmentService { get; set; }

    [Inject]
    IInstructorService InstructorService { get; set; }

    [Inject]
    IStringLocalizer<DepartmentCreate> Localizer { get; set; }

    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; }

    private CustomValidation _customValidation;

    public CreateDepartmentInputModel CreateDepartmentInputModel { get; set; } = new() { StartDate = DateTime.UtcNow.Date };
    public InstructorsLookupVM InstructorsLookup { get; set; }

    public bool ErrorVisible { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var instructorsLookup = await InstructorService.GetLookupAsync();
        InstructorsLookup = InstructorViewModelMapper.ToViewModel(instructorsLookup);

        CreateDepartmentInputModel.InstructorID = InstructorsLookup.Instructors[0].Id;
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
                await DepartmentService.CreateAsync(new CreateDepartmentDto(CreateDepartmentInputModel.Name, CreateDepartmentInputModel.Budget, CreateDepartmentInputModel.StartDate, CreateDepartmentInputModel.InstructorID));

                CreateDepartmentInputModel = new CreateDepartmentInputModel();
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
            catch (Exception)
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