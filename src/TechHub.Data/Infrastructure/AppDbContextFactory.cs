using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TechHub.Data.Infrastructure;

/// <summary>
/// Used by "dotnet ef migrations" commands.
/// Keeps migration tooling independent from the WPF host.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        TechHubPaths.EnsureAppFolder();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(TechHubPaths.ConnectionString)
            .Options;
        return new AppDbContext(options);
    }
}
