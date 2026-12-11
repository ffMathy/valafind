using System.Diagnostics;
using Valafind.Core.Configuration;
using Valafind.Core.Extraction;
using Valafind.Core.Indexing;

namespace Valafind.App.Platform;

/// <summary>
/// Opens a message found inside an Outlook data file (a <see cref="MailItemPath"/>): it is written out as an .eml file in
/// Valafind's data folder and opened with the default mail app. When the data file cannot be read because Outlook has
/// it open, Outlook is brought up instead (Windows); otherwise the data file is shown in the file manager.
/// </summary>
internal static class OutlookMessageOpener
{
    /// <summary>Where opened messages are written; files there older than a day are deleted on the next open.</summary>
    internal static string ExportDirectory => Path.Combine(AppPaths.DataDirectory, "opened-mail");

    public static void Open(string itemPath)
    {
        var dataFile = MailItemPath.DataFileOf(itemPath) ?? throw new ArgumentException("Not a message inside a data file.", nameof(itemPath));
        string? exported;
        try
        {
            AppPaths.EnsurePrivateDirectory(ExportDirectory);
            exported = OutlookDataFile.ExportToEml(itemPath, ExportDirectory, CancellationToken.None);
        }
        catch (IOException) when (OperatingSystem.IsWindows() && File.Exists(dataFile))
        {
            // Outlook has the file open, so it is running: bring it up.
            if (TryStartOutlook())
                return;
            exported = null;
        }
        catch (InvalidDataException)
        {
            exported = null;
        }

        if (exported is not null)
            ShellIntegration.Open(exported);
        else
            ShellIntegration.Reveal(dataFile);
    }

    private static bool TryStartOutlook()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo("outlook.exe") { UseShellExecute = true });
            return true;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return false;
        }
    }
}
