namespace TechHub.Data.Infrastructure;

/// <summary>
/// Local file locations for the Windows app.
/// Data lives in %LOCALAPPDATA%\TechHub so app updates never delete it.
/// </summary>
public static class TechHubPaths
{
    public static string AppFolder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TechHub");

    public static string DatabasePath => Path.Combine(AppFolder, "techhub.db");

    public static string ConnectionString => $"Data Source={DatabasePath}";

    public static void EnsureAppFolder() => Directory.CreateDirectory(AppFolder);
}
