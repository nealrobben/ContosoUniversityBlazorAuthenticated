using Bunit;
using FakeItEasy;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Shouldly;
using WebUINew.Client.Dtos.Instructors;
using WebUINew.Client.Pages.Instructors;
using WebUINew.Client.Services;
using WebUI.Client.Tests.Extensions;

namespace WebUI.Client.Tests.Pages.Instructors;

public class InstructorCreateTests : BunitTestBase
{
    [Fact]
    public async Task InstructorCreate_DisplayDialogCorrectly()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var uploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => uploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        comp.Find("h6").TrimmedText().ShouldBe(title);

        comp.FindAll("input")[0].Id.ShouldBe("LastName");
        comp.FindAll("input")[1].Id.ShouldBe("FirstName");
        comp.FindAll("input")[2].Id.ShouldBe("HireDate");
    }

    [Fact]
    public async Task InstructorCreate_WhenCancelButtonClicked_PopupCloses()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var uploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => uploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        await comp.Find("button[type='button']").ClickAsync();
        comp.Markup.Trim().ShouldBeEmpty();
    }

    [Fact]
    public async Task InstructorCreate_WhenCreateButtonClicked_PopupCloses()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var fakeUploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => fakeUploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        await comp.Find("#LastName").ChangeAsync("lastname");
        await comp.Find("#FirstName").ChangeAsync("Firstname");
        await comp.Find("#HireDate").ChangeAsync("01/03/2021");

        await comp.Find("button[type='submit']").ClickAsync();
        comp.Markup.Trim().ShouldBeEmpty();
    }

    [Fact]
    public async Task InstructorCreate_WhenCreateButtonClicked_InstructorServiceMustBeCalled()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var fakeUploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => fakeUploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        await comp.Find("#LastName").ChangeAsync("lastname");
        await comp.Find("#FirstName").ChangeAsync("Firstname");
        await comp.Find("#HireDate").ChangeAsync("01/03/2021");

        await comp.Find("button[type='submit']").ClickAsync();

        A.CallTo(() => fakeInstructorService.CreateAsync(A<CreateInstructorDto>.That.IsInstanceOf(typeof(CreateInstructorDto)))).MustHaveHappened();
    }

    [Fact]
    public async Task InstructorCreate_WhenExceptionCaughtAfterSave_ShowErrorMessage()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        A.CallTo(() => fakeInstructorService.CreateAsync(A<CreateInstructorDto>.Ignored)).ThrowsAsync(new Exception("error"));
        Context.Services.AddScoped(x => fakeInstructorService);

        var fakeUploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => fakeUploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        var dialog = dialogReference?.Dialog as InstructorCreate;

        await comp.Find("#LastName").ChangeAsync("lastname");
        await comp.Find("#FirstName").ChangeAsync("Firstname");
        await comp.Find("#HireDate").ChangeAsync("01/03/2021");

        await comp.Find("button[type='submit']").ClickAsync();

        dialog?.ErrorVisible.ShouldBe(true);
        comp.Find("div.mud-alert-message").TrimmedText().ShouldBe("An error occured during saving");
    }

    [Fact]
    public async Task InstructorCreate_WhenValidationFails_ShowErrorMessagesForFields()
    {
        var fakeInstructorService = A.Fake<IInstructorService>();
        Context.Services.AddScoped(x => fakeInstructorService);

        var fakeUploadService = A.Fake<IFileUploadService>();
        Context.Services.AddScoped(x => fakeUploadService);

        var comp = Context.Render<MudDialogProvider>();
        Assert.Empty(comp.Markup.Trim());

        var service = Context.Services.GetService<IDialogService>() as DialogService;
        Assert.NotNull(service);
        IDialogReference? dialogReference = null;

        const string title = "Create Instructor";
        await comp.InvokeAsync(async () => dialogReference = await service.ShowAsync<InstructorCreate>(title));
        Assert.NotNull(dialogReference);

        Assert.NotEmpty(comp.Markup.Trim());

        await comp.Find("#HireDate").ChangeAsync("");

        await comp.Find("button[type='submit']").ClickAsync();

        comp.FindAll("div.validation-message")[0].TrimmedText().ShouldBe("'Last Name' must not be empty.");
        comp.FindAll("div.validation-message")[1].TrimmedText().ShouldBe("'First Name' must not be empty.");
        comp.FindAll("div.validation-message")[2].TrimmedText().ShouldBe("The HireDate field must be a date.");
    }
}