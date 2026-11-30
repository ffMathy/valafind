using Valafind.Core.Platform;
using Xunit;

namespace Valafind.Core.Tests.Platform;

public sealed class CloudFoldersTests
{
    [Fact]
    public void A_file_anywhere_in_a_cloud_folder_is_in_it_and_a_look_alike_folder_is_not()
    {
        var folders = new CloudFolders([Path.Combine("home", "OneDrive")], StringComparison.Ordinal);
        Assert.True(folders.Contains(Path.Combine("home", "OneDrive", "budget.xlsx")));
        Assert.True(folders.Contains(Path.Combine("home", "OneDrive", "Work", "2026", "plan.docx")));
        Assert.False(folders.Contains(Path.Combine("home", "OneDriveBackup", "plan.docx")));
        Assert.False(folders.Contains(Path.Combine("home", "notes.txt")));
    }

    [Fact]
    public void Only_cloud_folders_that_exist_are_kept()
    {
        var home = Path.Combine(Path.GetTempPath(), "valafind-cloud-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(home, "Dropbox"));
        try
        {
            var folders = CloudFolders.Find(home, _ => null, () => []);
            Assert.Contains(Path.Combine(home, "Dropbox") + Path.DirectorySeparatorChar, folders.Roots);
            Assert.True(folders.Contains(Path.Combine(home, "Dropbox", "a.txt")));
            Assert.False(folders.Contains(Path.Combine(home, "Documents", "a.txt")));
            Assert.All(folders.Roots, root => Assert.True(Directory.Exists(root)));
        }
        finally
        {
            Directory.Delete(home, true);
        }
    }

    [Fact]
    public void On_Windows_the_OneDrive_folders_and_registered_sync_roots_count()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "OneDrive and sync roots are looked up on Windows only.");
        var home = Path.Combine(Path.GetTempPath(), "valafind-cloud-" + Guid.NewGuid().ToString("N"));
        var business = Path.Combine(home, "OneDrive - Contoso");
        var drive = Path.Combine(home, "Google Drive");
        Directory.CreateDirectory(business);
        Directory.CreateDirectory(drive);
        try
        {
            var folders = CloudFolders.Find(home, _ => null, () => [drive]);
            Assert.True(folders.Contains(Path.Combine(business, "report.docx")));
            Assert.True(folders.Contains(Path.Combine(drive, "photo.jpg")));
        }
        finally
        {
            Directory.Delete(home, true);
        }
    }
}
