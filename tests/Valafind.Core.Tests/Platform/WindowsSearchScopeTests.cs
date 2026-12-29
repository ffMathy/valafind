using Valafind.Core.Platform;
using Xunit;

namespace Valafind.Core.Tests.Platform;

public sealed class WindowsSearchScopeTests
{
    private const string Home = @"C:\Users\me";

    private static WindowsSearchLocations? Resolve(SearchScopeRule[] rules, Func<string, bool?>? isIncluded = null,
        Func<string, bool>? exists = null) =>
        WindowsSearchScope.Resolve(rules, Home, isIncluded ?? (_ => null), exists ?? (_ => true),
            parent => parent == @"C:\Users" ? [@"C:\Users\me", @"C:\Users\Default"] : []);

    [Theory]
    [InlineData(@"file:///C:\Users\", @"C:\Users\")]
    [InlineData("file:///C:/Users/", @"C:\Users\")]
    [InlineData("file:///D:", @"D:\")]
    [InlineData(@"FILE:///D:\[6d8e0e62-43f8-4a4e-9a54-0d8d3f1c2b7a]\Photos\", @"D:\Photos\")]
    [InlineData(@"file:///D:\[6d8e0e62-43f8-4a4e-9a54-0d8d3f1c2b7a]\", @"D:\")]
    [InlineData(@"file:///D:\[2024] Photos\", @"D:\[2024] Photos\")]
    [InlineData("file://server/share/", @"\\server\share\")]
    [InlineData(@"file:///\\server\share\", @"\\server\share\")]
    [InlineData(@"file:///*\temp\", null)]
    [InlineData("iehistory://{S-1-5-21}/", null)]
    [InlineData("mapi16://{S-1-5-21}/", null)]
    [InlineData("file:///", null)]
    public void OnlyFileLocationsHaveAPath(string url, string? path) => Assert.Equal(path, WindowsSearchScope.ToPath(url));

    [Fact]
    public void TheIndexedLocationsAreListedWithWhatWindowsLeavesOutOfThem()
    {
        var found = Resolve(
        [
            new(@"file:///C:\ProgramData\Microsoft\Windows\Start Menu\", true),
            new(@"file:///C:\Users\", true),
            new(@"file:///C:\Users\me\Documents\", true), // inside C:\Users
            new("iehistory://{S-1-5-21}/", true),
            new(@"file:///C:\Users\*\AppData\", false),
            new(@"file:///C:\Users\me\Private\", false),
            new(@"file:///D:\Elsewhere\", false), // in no indexed location
            new(@"file:///*\temp\", false),
        ]);

        Assert.NotNull(found);
        Assert.Equal([@"C:\ProgramData\Microsoft\Windows\Start Menu", @"C:\Users"], found.Folders);
        // The home folder's AppData is left to the built-in rule, which keeps the mail apps' mail.
        Assert.Equal([@"C:\Users\Default\AppData", @"C:\Users\me\Private"], found.Excludes);
    }

    [Fact]
    public void AWholeDriveKeepsItsOwnExcludes()
    {
        var found = Resolve([new(@"file:///C:\", true), new(@"file:///C:\Windows\", false), new(@"file:///C:\Program Files\", false)]);

        Assert.NotNull(found);
        Assert.Equal([@"C:\"], found.Folders);
        Assert.Equal([@"C:\Windows", @"C:\Program Files"], found.Excludes);
    }

    [Fact]
    public void WindowsVerdictOverrulesARule()
    {
        var found = Resolve(
            [new(@"file:///C:\Users\", true), new(@"file:///D:\Photos\", true), new(@"file:///D:\Photos\Raw\", false)],
            url => url != @"file:///C:\Users\");

        Assert.NotNull(found);
        Assert.Equal([@"D:\Photos"], found.Folders);
        Assert.Empty(found.Excludes);
    }

    [Fact]
    public void WithoutAFolderThatExistsThereIsNoAnswer()
    {
        Assert.Null(Resolve([]));
        Assert.Null(Resolve([new(@"file:///E:\Gone\", true)], exists: _ => false));
        Assert.Null(Resolve([new("iehistory://{S-1-5-21}/", true)]));
    }

    [Fact]
    public void ReadingFromThisComputerGivesFoldersThatExistOrNothing()
    {
        var found = WindowsSearchScope.Read(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        if (!OperatingSystem.IsWindows())
            Assert.Null(found);
        TestContext.Current.TestOutputHelper?.WriteLine(found is null
            ? "no answer from Windows Search"
            : $"folders: {string.Join(", ", found.Folders)}; excludes: {string.Join(", ", found.Excludes)}");
        // CI turns Windows Search on for this test; elsewhere it may be off.
        if (Environment.GetEnvironmentVariable("VALAFIND_TEST_WINDOWS_SEARCH") == "1")
            Assert.NotNull(found);
        if (found is not null)
        {
            Assert.NotEmpty(found.Folders);
            Assert.All(found.Folders, folder => Assert.True(Directory.Exists(folder)));
        }
    }
}
