using Blazored.LocalStorage;
using FluentValidation;
using MudBlazor.Services;
using WebUI.Client.InputModels.Courses;
using WebUI.Client.Services;

namespace WebUI.Client;

public static class ClientDependencies
{
    public static void Register(IServiceCollection services)
    {
        services.AddMudServices();
        services.AddLocalization(opts => { opts.ResourcesPath = "Localization"; });

        services.AddScoped<ClientSettingService>();
        services.AddScoped<IFileUploadService, FileUploadService>();

        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IInstructorService, InstructorService>();
        services.AddScoped<IStudentService, StudentService>();

        services.AddBlazoredLocalStorage();
        services.AddValidatorsFromAssemblyContaining<CreateCourseInputModel>();
    }
}