using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUINew.Client.Extensions;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.ViewModels.Common;
using WebUINew.Client.ViewModels.Instructors;

namespace WebUINew.Client.Pages.Instructors;

public partial class Instructors
{
    [Inject]
    public IStringLocalizer<Instructors> Localizer { get; set; }

    [Inject]
    public IInstructorService InstructorService { get; set; }

    [Inject]
    public ISnackbar SnackBar { get; set; }

    [Inject]
    public IDialogService DialogService { get; set; }

    private MudTable<InstructorOverviewVM> Table;

    public OverviewVM<InstructorOverviewVM> InstructorsOverview { get; set; } = new();

    public int? SelectedInstructorId { get; set; }
    public int? SelectedCourseId { get; set; }

    protected override void OnInitialized()
    {
        SnackBar.Configuration.PositionClass = Defaults.Classes.Position.BottomRight;
        SnackBar.Configuration.ClearAfterNavigation = true;
    }

    private async Task GetInstructors()
    {
        await Table.ReloadServerData();
    }

    public async Task DeleteInstructor(int instructorId, string name)
    {
        bool? dialogResult = await DialogService.ShowMessageBoxAsync(Localizer["Confirm"], Localizer["DeleteConfirmation", name],
            yesText: Localizer["Delete"], cancelText: Localizer["Cancel"]);

        if (dialogResult == true)
        {
            try
            {
                await InstructorService.DeleteAsync(instructorId.ToString());

                SnackBar.Add(Localizer["DeleteFeedback", name], Severity.Success);
                await GetInstructors();
            }
            catch (System.Exception)
            {
                SnackBar.Add(Localizer["DeleteErrorFeedback", name], Severity.Error);
            }
        }
    }

    public void SelectInstructor(int instructorId)
    {
        SelectedInstructorId = instructorId;
        SelectedCourseId = null;
    }

    public void OnCourseSelected(int courseId)
    {
        SelectedCourseId = courseId;
    }

    public async Task OpenInstructorDetails(int instructorId)
    {
        var parameters = new DialogParameters
        {
            { "InstructorId", instructorId }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.Medium };

        await DialogService.ShowAsync<InstructorDetails>(Localizer["InstructorDetails"], parameters, options);
    }

    public async Task OpenInstructorEdit(int instructorId)
    {
        var parameters = new DialogParameters
        {
            { "InstructorId", instructorId }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.Medium };

        var dialog = await DialogService.ShowAsync<InstructorEdit>(Localizer["InstructorEdit"], parameters, options);

        var result = await dialog.Result;

        if (result?.Data != null && (bool)result.Data)
        {
            await GetInstructors();
        }
    }

    public async Task OpenCreateInstructor()
    {
        var options = new DialogOptions { MaxWidth = MaxWidth.Medium };

        var dialog = await DialogService.ShowAsync<InstructorCreate>(Localizer["CreateInstructor"], options);
        var result = await dialog.Result;

        if (result?.Data != null && (bool)result.Data)
        {
            await GetInstructors();
        }
    }

    public async Task Filter()
    {
        await GetInstructors();
    }

    public async Task BackToFullList()
    {
        InstructorsOverview.MetaData.SearchString = "";
        await GetInstructors();
    }

    public async Task<TableData<InstructorOverviewVM>> ServerReload(TableState state, CancellationToken ct)
    {
        //var searchString = InstructorsOverview?.MetaData.SearchString ?? "";
        //var sortString = state.GetSortString();

        //var result = await InstructorService.GetAllAsync(sortString, state.Page, searchString, state.PageSize, ct);

        //return new TableData<InstructorOverviewVM>
        //{
        //    TotalItems = result.MetaData.TotalRecords,
        //    Items = result.Records.Select(InstructorViewModelMapper.ToViewModel).ToList()
        //};

        return new TableData<InstructorOverviewVM>()
        {
            TotalItems = 1,
            Items = new List<InstructorOverviewVM>()
            {
                new InstructorOverviewVM()
                {
                    InstructorId = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    HireDate = DateTime.Now,
                    OfficeLocation = "Test",
                    CourseAssignments = new List<CourseAssignmentVM>()
                }
            }
        };
    }

    public string InstructorsSelectRowClassFunc(InstructorOverviewVM instructor, int rowNumber)
    {
        if (instructor?.InstructorId == SelectedInstructorId)
            return "mud-theme-primary";

        return "";
    }
}