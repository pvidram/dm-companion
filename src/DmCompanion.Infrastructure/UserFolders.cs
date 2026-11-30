namespace DmCompanion.Infrastructure;

/// <summary>Home, Desktop, Documents and Downloads, when they exist, as quick-access shortcuts of the folder picker.</summary>
public static class UserFolders
{
    private const string DownloadKey = "XDG_DOWNLOAD_DIR=";

    /// <param name="pathComparer">Case-insensitive on Windows, where C:\Users\u and c:\users\u are the same folder.</param>
    public static IReadOnlyList<string> From(IEnumerable<string?> candidates, Func<string, bool> exists, StringComparer pathComparer) =>
        candidates
            .OfType<string>()
            .Where(path => path.Length > 0 && exists(path))
            .Distinct(pathComparer)
            .ToList();

    public static IReadOnlyList<string> Current()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return From(
            [
                home,
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                home.Length > 0 ? DownloadsFolder(home, OperatingSystem.IsLinux() ? ReadUserDirs(home) : null) : null,
            ],
            Directory.Exists,
            OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
    }

    /// <summary>
    /// The Downloads folder. .NET has no SpecialFolder for it; on Linux it comes from XDG_DOWNLOAD_DIR in user-dirs.dirs,
    /// which a Spanish desktop sets to ~/Descargas. Without that line (or on Windows, where the physical name is always
    /// Downloads) it falls back to ~/Downloads.
    /// </summary>
    public static string DownloadsFolder(string home, string? userDirs)
    {
        var fallback = Path.Combine(home, "Downloads");
        var line = userDirs?.Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.StartsWith(DownloadKey, StringComparison.Ordinal));
        if (line is null) return fallback;

        var value = line[DownloadKey.Length..].Trim('"');
        // user-dirs.dirs only allows "$HOME/..." or an absolute path.
        if (value.StartsWith("$HOME", StringComparison.Ordinal)) return home + value["$HOME".Length..];
        return value.StartsWith('/') ? value : fallback;
    }

    private static string? ReadUserDirs(string home)
    {
        var configHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") is { Length: > 0 } xdg ? xdg : Path.Combine(home, ".config");
        try
        {
            return File.ReadAllText(Path.Combine(configHome, "user-dirs.dirs"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Without user-dirs.dirs (no XDG desktop) the default ~/Downloads is used.
            return null;
        }
    }
}
