using WebUINew.Client.Services;

namespace WebUINew.Client;

public static class ClientDependencies
{
    public static void Register(IServiceCollection services)
    {
        services.AddScoped<ClientSettingService>();
        services.AddScoped<IFileUploadService, FileUploadService>();

        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IInstructorService, InstructorService>();
        services.AddScoped<IStudentService, StudentService>();
    }
}
