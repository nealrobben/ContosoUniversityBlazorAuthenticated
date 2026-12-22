using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;
using WebUINew.Client.Mappers;
using WebUINew.Client.Services;
using WebUINew.Client.ViewModels.Students;

namespace WebUINew.Client.Pages.Students;

public partial class StudentDetails
{
    [Inject]
    public IStudentService StudentService { get; set; }

    [Inject]
    IStringLocalizer<StudentDetails> Localizer { get; set; }

    [CascadingParameter]
    IMudDialogInstance MudDialog { get; set; }

    [Parameter]
    public int StudentId { get; set; }

    public StudentDetailVM Student { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        var student = await StudentService.GetAsync(StudentId.ToString());
        Student = StudentViewModelMapper.ToViewModel(student);
    }

    public void Close()
    {
        MudDialog.Cancel();
    }
}