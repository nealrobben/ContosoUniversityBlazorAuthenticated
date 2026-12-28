using AutoFixture;
using Bunit;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Shouldly;
using WebUINew.Client.Dtos.Common;
using WebUINew.Client.Dtos.Departments;
using WebUINew.Client.Dtos.Instructors;
using WebUINew.Client.Services;
using WebUI.Client.Tests.Extensions;

namespace WebUI.Client.Tests.Pages.Departments;

public class DepartmentsTests : BunitTestBase
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void Departments_ClickCreateButton_OpensDialog()
    {
        var fakeDepartmentService = A.Fake<IDepartmentService>();
        Context.Services.AddScoped(x => fakeDepartmentService);

        var fixture = new Fixture();
        var instructorsLookupDto = fixture.Create<InstructorsLookupDto>();

        var fakeInstructorService = A.Fake<IInstructorService>();
        A.CallTo(() => fakeInstructorService.GetLookupAsync()).Returns(instructorsLookupDto);
        Context.Services.AddScoped(x => fakeInstructorService);

        var dialog = RenderComponent<MudDialogProvider>();

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.Find("h2").TrimmedText().ShouldBe("Departments");
        comp.Find("#CreateButton").ShouldNotBeNull();

        comp.Find("#CreateButton").Click();

        Assert.NotEmpty(dialog.Markup.Trim());
    }

    [Fact]
    public void Departments_ClickSearch_CallsDepartmentService()
    {
        var fakeDepartmentService = A.Fake<IDepartmentService>();
        Context.Services.AddScoped(x => fakeDepartmentService);

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.Find("#SearchButton").ShouldNotBeNull();
        comp.Find("#SearchButton").Click();

        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).MustHaveHappened();
    }

    [Fact]
    public void Departments_ClickBackToFullList_CallsDepartmentService()
    {
        var fakeDepartmentService = A.Fake<IDepartmentService>();
        Context.Services.AddScoped(x => fakeDepartmentService);

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.Find("#BackToFullListButton").ShouldNotBeNull();
        comp.Find("#BackToFullListButton").Click();

        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).MustHaveHappened();
    }

    [Fact]
    public void Departments_ClickDetailsButton_OpensDialog()
    {
        var departmentsOverviewDto = _fixture.Create<OverviewDto<DepartmentOverviewDto>>();

        var fakeDepartmentService = A.Fake<IDepartmentService>();
        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).Returns(departmentsOverviewDto);
        Context.Services.AddScoped(x => fakeDepartmentService);

        var dialog = RenderComponent<MudDialogProvider>();

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.FindAll(".OpenDepartmentDetailsButton")[0].ShouldNotBeNull();
        comp.FindAll(".OpenDepartmentDetailsButton")[0].Click();

        Assert.NotEmpty(dialog.Markup.Trim());
    }

    [Fact]
    public void Departments_ClickEditButton_OpensDialog()
    {
        var departmentsOverviewDto = _fixture.Create<OverviewDto<DepartmentOverviewDto>>();

        var fakeDepartmentService = A.Fake<IDepartmentService>();
        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).Returns(departmentsOverviewDto);
        Context.Services.AddScoped(x => fakeDepartmentService);

        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var dialog = RenderComponent<MudDialogProvider>();

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.FindAll(".OpenDepartmentEditButton")[0].ShouldNotBeNull();
        comp.FindAll(".OpenDepartmentEditButton")[0].Click();

        Assert.NotEmpty(dialog.Markup.Trim());
    }

    [Fact]
    public void Departments_ClickDeleteButton_ShowsConfirmationDialog()
    {
        var departmentsOverviewDto = _fixture.Create<OverviewDto<DepartmentOverviewDto>>();

        var fakeDepartmentService = A.Fake<IDepartmentService>();
        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).Returns(departmentsOverviewDto);
        Context.Services.AddScoped(x => fakeDepartmentService);

        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var dialog = RenderComponent<MudDialogProvider>();

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.FindAll(".DepartmentDeleteButton")[0].ShouldNotBeNull();
        comp.FindAll(".DepartmentDeleteButton")[0].Click();

        Assert.NotEmpty(dialog.Markup.Trim());

        dialog.Find(".mud-dialog-content").TrimmedText().ShouldBe($"Are you sure you want to delete the department {departmentsOverviewDto.Records[0].Name}?");
    }

    [Fact]
    public void Departments_ClickDeleteButtonAndConfirm_DepartmentServiceShouldBeCalled()
    {
        var departmentsOverviewDto = _fixture.Create<OverviewDto<DepartmentOverviewDto>>();

        var fakeDepartmentService = A.Fake<IDepartmentService>();
        A.CallTo(() => fakeDepartmentService.GetAllAsync(A<string>.Ignored, A<int?>.Ignored, A<string>.Ignored, A<int?>.Ignored, A<CancellationToken>.Ignored)).Returns(departmentsOverviewDto);
        Context.Services.AddScoped(x => fakeDepartmentService);

        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var dialog = RenderComponent<MudDialogProvider>();

        var comp = RenderComponent<WebUINew.Client.Pages.Departments.Departments>();
        Assert.NotEmpty(comp.Markup.Trim());

        comp.FindAll(".DepartmentDeleteButton")[0].ShouldNotBeNull();
        comp.FindAll(".DepartmentDeleteButton")[0].Click();

        Assert.NotEmpty(dialog.Markup.Trim());

        dialog.FindAll("button")[1].ShouldNotBeNull();
        dialog.FindAll("button")[1].Click();

        A.CallTo(() => fakeDepartmentService.DeleteAsync(A<string>.Ignored)).MustHaveHappened();
    }
}