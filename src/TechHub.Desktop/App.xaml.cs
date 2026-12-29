using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TechHub.Data.Features.Categories;
using TechHub.Data.Features.Customers;
using TechHub.Data.Features.Services;
using TechHub.Data.Features.Settings;
using TechHub.Data.Infrastructure;

namespace TechHub.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        services.AddWpfBlazorWebView();

        TechHubPaths.EnsureAppFolder();
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(TechHubPaths.ConnectionString));
        services.AddSingleton<DatabaseInitializer>();
        services.AddScoped<SettingsService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<ServiceCatalogService>();
        services.AddScoped<CustomerService>();

        var provider = services.BuildServiceProvider();

        using (var scope = provider.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().Initialize();
        }

        Resources.Add("services", provider);
        new MainWindow().Show();
    }
}
