using Application;
using Application.Common.Interfaces;
using Application.Program.Commands.SeedData;
using Infrastructure;
using Infrastructure;
using Infrastructure.Persistence;
using Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MudBlazor.Services;
using System.Diagnostics.CodeAnalysis;
using WebUINew.Client;
using WebUINew.Components;
using WebUINew.Filters;
using WebUINew.Services;
using Serilog;

namespace WebUINew;

[ExcludeFromCodeCoverage]
public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(options => options.Filters.Add(new ApiExceptionFilterAttribute()));
        builder.Services.AddRazorPages();

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents()
            .AddInteractiveWebAssemblyComponents();

        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Services.AddMudServices();
        builder.Services.AddLocalization(opts => { opts.ResourcesPath = "Localization"; });

        builder.Services.AddScoped(sp => new HttpClient
        {
            BaseAddress = new Uri(builder.Configuration["BaseAddress"] ?? "https://localhost:5001/") //TODO: 5001 gives errors
        });

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

        builder.Services.AddHttpContextAccessor();

        //TODO: Why error?
        //builder.Services.AddHealthChecks().AddDbContextCheck<SchoolContext>();

        ClientDependencies.Register(builder.Services);

        // Customise default API behaviour
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = true;
        });

        //TODO: Missing package reference?
        //builder.Services.AddSwaggerDocument();

        var app = builder.Build();

        if (!app.Configuration.GetValue<bool>("UseInMemoryDatabase"))
        {
            await MigrateDatabase(app.Services);
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseWebAssemblyDebugging();

            //Do NOT use this method with .Net 5, it will give an exception when processing a request
            //app.UseDatabaseErrorPage(); //NOSONAR
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        //TODO: Error at runtime -> Missing package reference?
        //app.UseHealthChecks("/health");

        //TODO: Missing package references?
        //app.UseOpenApi();
        //app.UseSwaggerUi(settings =>
        //{
        //});

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAntiforgery();

        app.MapRazorPages();
        app.MapControllers();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode()
            .AddInteractiveWebAssemblyRenderMode()
            .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

        try
        {
            Log.Information("Application Starting.");
            await app.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "The Application failed to start.");
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    private static async Task MigrateDatabase(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        try
        {
            var context = serviceProvider.GetRequiredService<SchoolContext>();

            await context.Database.EnsureCreatedAsync();

            var mediator = serviceProvider.GetRequiredService<IMediator>();
            await mediator.Send(new SeedDataCommand(), CancellationToken.None);
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        }
    }
}