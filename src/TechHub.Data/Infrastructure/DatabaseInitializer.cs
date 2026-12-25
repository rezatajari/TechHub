using Microsoft.EntityFrameworkCore;
using TechHub.Data.Features.Settings;

namespace TechHub.Data.Infrastructure;

public class DatabaseInitializer
{
    private readonly AppDbContext _db;

    public DatabaseInitializer(AppDbContext db) => _db = db;

    /// <summary>
    /// Creates the SQLite file and applies migrations on app start.
    /// Safe to call every launch.
    /// </summary>
    public void Initialize()
    {
        TechHubPaths.EnsureAppFolder();
        _db.Database.Migrate();

        if (!_db.Settings.Any())
        {
            _db.Settings.Add(new AppSettings { Id = "main", UpdatedAt = DateTime.Now });
            _db.SaveChanges();
        }
    }
}
