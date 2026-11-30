namespace DmCompanion.Infrastructure.Tests;

public sealed class UserFoldersTests
{
    [Fact]
    public void From_keeps_existing_distinct_folders_in_order()
    {
        var existing = new HashSet<string> { "/home/u", "/home/u/Documents", "/home/u/Downloads" };
        UserFolders.From(["/home/u", "", null, "/home/u/Desktop", "/home/u/Documents", "/home/u", "/home/u/Downloads"], existing.Contains, StringComparer.Ordinal)
            .Should().Equal("/home/u", "/home/u/Documents", "/home/u/Downloads");
    }

    [Fact]
    public void From_drops_folders_that_differ_only_in_case_with_a_case_insensitive_comparer()
    {
        UserFolders.From([@"C:\Users\u", @"c:\users\u", @"C:\Users\u\Documents"], _ => true, StringComparer.OrdinalIgnoreCase)
            .Should().Equal(@"C:\Users\u", @"C:\Users\u\Documents");
    }

    [Fact]
    public void Downloads_folder_is_home_Downloads_without_user_dirs_file()
    {
        UserFolders.DownloadsFolder("/home/u", null).Should().Be(Path.Combine("/home/u", "Downloads"));
    }

    [Fact]
    public void Downloads_folder_follows_a_translated_xdg_download_dir()
    {
        const string userDirs = "# Comentario\nXDG_DESKTOP_DIR=\"$HOME/Escritorio\"\nXDG_DOWNLOAD_DIR=\"$HOME/Descargas\"\n";

        UserFolders.DownloadsFolder("/home/u", userDirs).Should().Be("/home/u/Descargas");
    }

    [Fact]
    public void Downloads_folder_accepts_an_absolute_xdg_download_dir()
    {
        UserFolders.DownloadsFolder("/home/u", "XDG_DOWNLOAD_DIR=\"/datos/descargas\"").Should().Be("/datos/descargas");
    }

    [Fact]
    public void Downloads_folder_ignores_a_commented_out_xdg_download_dir()
    {
        UserFolders.DownloadsFolder("/home/u", "# XDG_DOWNLOAD_DIR=\"$HOME/Descargas\"").Should().Be(Path.Combine("/home/u", "Downloads"));
    }

    [Fact]
    public void Downloads_folder_ignores_a_relative_xdg_download_dir()
    {
        UserFolders.DownloadsFolder("/home/u", "XDG_DOWNLOAD_DIR=\"Descargas\"").Should().Be(Path.Combine("/home/u", "Downloads"));
    }
}
