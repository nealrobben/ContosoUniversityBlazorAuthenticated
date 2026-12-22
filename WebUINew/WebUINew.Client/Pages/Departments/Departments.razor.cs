using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUINew.Client.Extensions;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.ViewModels.Common;
using WebUINew.Client.ViewModels.Departments;

namespace WebUINew.Client.Pages.Departments;

public partial class Departments
{
    [Inject]
    public IDialogService DialogService { get; set; }

    [Inject]
    public ISnackbar SnackBar { get; set; }

    [Inject]
    public IDepartmentService DepartmentService { get; set; }

    [Inject]
    public IStringLocalizer<Departments> Localizer { get; set; }

    private MudTable<DepartmentOverviewVM> Table;

    public OverviewVM<DepartmentOverviewVM> DepartmentsOverview { get; set; } = new();

    protected override void OnInitialized()
    {
        SnackBar.Configuration.PositionClass = Defaults.Classes.Position.BottomRight;
        SnackBar.Configuration.ClearAfterNavigation = true;
    }

    private async Task GetDepartments()
    {
        await Table.ReloadServerData();
    }

    public async Task DeleteDepartment(int departmentId, string departmentName)
    {
        bool? dialogResult = await DialogService.ShowMessageBoxAsync(Localizer["Confirm"], Localizer["DeleteConfirmation", departmentName],
            yesText: Localizer["Delete"], cancelText: Localizer["Cancel"]);

        if (dialogResult == true)
        {
            try
            {
                await DepartmentService.DeleteAsync(departmentId.ToString());

                SnackBar.Add(Localizer["DeleteFeedback", departmentName], Severity.Success);
                await GetDepartments();
            }
            catch (System.Exception)
            {
                SnackBar.Add(Localizer["DeleteErrorFeedback", departmentName], Severity.Error);
            }
        }
    }

    public async Task OpenDepartmentDetails(int departmentId)
    {
        var parameters = new DialogParameters
        {
            { "DepartmentId", departmentId }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.ExtraSmall };

        await DialogService.ShowAsync<DepartmentDetails>(Localizer["DepartmentDetails"], parameters, options);
    }

    public async Task OpenDepartmentEdit(int departmentId)
    {
        var parameters = new DialogParameters
        {
            { "DepartmentId", departmentId }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.ExtraSmall };

        var dialog = await DialogService.ShowAsync<DepartmentEdit>(Localizer["DepartmentEdit"], parameters, options);

        var result = await dialog.Result;

        if (result?.Data != null && (bool)result.Data)
        {
            await GetDepartments();
        }
    }

    public async Task OpenDepartmentCreate()
    {
        var options = new DialogOptions { MaxWidth = MaxWidth.Large };

        var dialog = await DialogService.ShowAsync<DepartmentCreate>(Localizer["CreateDepartment"], options);
        var result = await dialog.Result;

        if (result?.Data != null && (bool)result.Data)
        {
            await GetDepartments();
        }
    }

    public async Task Filter()
    {
        await GetDepartments();
    }

    public async Task BackToFullList()
    {
        DepartmentsOverview.MetaData.SearchString = "";
        await GetDepartments();
    }

    public async Task<TableData<DepartmentOverviewVM>> ServerReload(TableState state, CancellationToken ct)
    {
        //var searchString = DepartmentsOverview?.MetaData.SearchString ?? "";
        //var sortString = state.GetSortString();

        //var result = await DepartmentService.GetAllAsync(sortString, state.Page, searchString, state.PageSize, ct);

        //return new TableData<DepartmentOverviewVM>
        //{
        //    TotalItems = result.MetaData.TotalRecords,
        //    Items = result.Records.Select(DepartmentViewModelMapper.ToViewModel)
        //};

        return new TableData<DepartmentOverviewVM>()
        {
            TotalItems = 1,
            Items = new List<DepartmentOverviewVM>()
            {
                new DepartmentOverviewVM()
                {
                    DepartmentId = 1,
                    Name = "Test",
                    Budget = 1000,
                    StartDate = DateTime.Now,
                    AdministratorName = "Test Instructor"
                }
            }
        };
    }
}