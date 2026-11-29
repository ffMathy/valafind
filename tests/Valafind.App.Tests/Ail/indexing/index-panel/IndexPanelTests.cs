// ail-derived-from: IndexPanel@668f083beaf8ffac
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Valafind.App.Tests.Headless;
using Xunit;

namespace Valafind.App.Tests.Ail;

[Collection(HeadlessUiDefinition.Name)]
public sealed class IndexPanelTests(HeadlessFixture fixture)
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(90);

    private static readonly string[] StageNames = ["Documents", "Pictures", "Audio", "Video"];

    [Fact(DisplayName = "the panel shows while new files are indexed")]
    public Task ThePanelShowsWhileNewFilesAreIndexed() => AppHarness.RunAsync(fixture, async app =>
    {
        // Given Valafind was up to date and the user saved 25 new notes in the home folder
        await app.StartAsync();
        await app.WaitUntilIndexedAsync();
        for (var i = 1; i <= 25; i++)
        {
            app.SaveText($"note-{i:00}.txt", $"Note {i}: {AppHarness.Unique()} about the garden, the weather and the week ahead.");
        }

        // When the user opens the launcher with nothing typed
        app.ShowLauncher();

        // Then the "Index" panel shows, with its tabs, state and meters
        var texts = await WaitForTextsAsync(app, t => t.Contains("Indexing in the background"));

        Assert.Contains("Index", texts);
        Assert.Contains("Phase 1 · Frequently used", texts);
        Assert.Contains("Phase 2 · Home folder", texts);
        Assert.Contains(texts, t => Regex.IsMatch(t.Trim(), @"^\d+%$"));
        Assert.Contains("Indexing in the background", texts);
        Assert.Contains("CPU", texts);
        Assert.Contains("Disk", texts);

        // And under the tab of the phase under way, the four stages with their counts
        foreach (var name in StageNames)
        {
            Assert.Contains(name, texts);
        }
        for (var n = 1; n <= 4; n++)
        {
            Assert.Contains($"Stage {n} of 4", texts);
            Assert.NotNull(StageCount(texts, n));
        }

        // ... growing as files are done
        var first = StageCount(texts, 1)!.Value;
        var latest = first;
        var deadline = DateTime.UtcNow + Patience;
        while (DateTime.UtcNow < deadline && latest.Done <= first.Done)
        {
            await Task.Delay(25);
            var now = AppHarness.Texts(app.LauncherWindow!).ToList();
            if (!now.Contains("Indexing in the background"))
            {
                break;
            }
            var count = StageCount(now, 1);
            if (count is not null && count.Value.Done > latest.Done)
            {
                latest = count.Value;
            }
        }
        Assert.True(latest.Done > first.Done,
            $"Documents stage did not grow while the panel showed: first {first.Done} of {first.Total}, last {latest.Done} of {latest.Total}");

        AppHarness.SaveScreen(app.LauncherWindow!, "the-panel-shows-while-new-files-are-indexed.png");
    });

    [Fact(DisplayName = "the panel gives way to \"Up to date\"")]
    public Task ThePanelGivesWayToUpToDate() => AppHarness.RunAsync(fixture, async app =>
    {
        // Given the panel shows while files are indexed
        await app.StartAsync();
        await app.WaitUntilIndexedAsync();
        for (var i = 1; i <= 10; i++)
        {
            app.SaveText($"memo-{i:00}.txt", $"Memo {i}: {AppHarness.Unique()} on the plans for the trip.");
        }
        app.ShowLauncher();
        await WaitForTextsAsync(app, t => t.Contains("Indexing in the background"));

        // When the last file is done
        await app.WaitUntilIndexedAsync();

        // Then the panel is gone and the footer reads "Up to date"
        var texts = await WaitForTextsAsync(app, t =>
            t.Contains("Up to date")
            && !t.Contains("Phase 1 · Frequently used")
            && !t.Any(x => x.StartsWith("Phase 2 · ", StringComparison.Ordinal)));

        Assert.Contains("Up to date", texts);
        Assert.DoesNotContain("Phase 1 · Frequently used", texts);
        Assert.DoesNotContain(texts, x => x.StartsWith("Phase 2 · ", StringComparison.Ordinal));
        Assert.DoesNotContain("Indexing in the background", texts);
        for (var n = 1; n <= 4; n++)
        {
            Assert.DoesNotContain($"Stage {n} of 4", texts);
        }

        AppHarness.SaveScreen(app.LauncherWindow!, "the-panel-gives-way-to-up-to-date.png");
    });

    [Fact(DisplayName = "pausing shows in the panel")]
    public Task PausingShowsInThePanel() => AppHarness.RunAsync(fixture, async app =>
    {
        await app.StartAsync();

        // When the user chooses "Pause indexing" in the launcher's menu
        await app.SetPausedAsync(true);
        app.ShowLauncher();

        // Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
        var texts = await WaitForTextsAsync(app, t =>
            t.Contains("Paused by you") && t.Any(x => x.TrimEnd().EndsWith("· paused", StringComparison.Ordinal)));

        Assert.Contains("Paused by you", texts);
        Assert.Contains(texts, x => x.TrimEnd().EndsWith("· paused", StringComparison.Ordinal));

        AppHarness.SaveScreen(app.LauncherWindow!, "pausing-shows-in-the-panel.png");
    });

    private static async Task<List<string>> WaitForTextsAsync(dynamic app, Func<List<string>, bool> condition)
    {
        var deadline = DateTime.UtcNow + Patience;
        List<string> texts;
        while (true)
        {
            texts = ((IEnumerable<string>)AppHarness.Texts(app.LauncherWindow!)).ToList();
            if (condition(texts) || DateTime.UtcNow >= deadline)
            {
                return texts;
            }
            await Task.Delay(25);
        }
    }

    // Reads a stage's "done of total" from the texts that follow its "Stage n of 4" line,
    // whether the count is one text or split into the number and "of total".
    private static (int Done, int Total)? StageCount(IReadOnlyList<string> texts, int n)
    {
        var start = -1;
        for (var i = 0; i < texts.Count; i++)
        {
            if (texts[i].Trim() == $"Stage {n} of 4")
            {
                start = i;
                break;
            }
        }
        if (start < 0)
        {
            return null;
        }

        var parts = new List<string>();
        for (var i = start + 1; i < texts.Count && i <= start + 8; i++)
        {
            if (texts[i].TrimStart().StartsWith("Stage ", StringComparison.Ordinal))
            {
                break;
            }
            parts.Add(texts[i].Trim());
        }

        var match = Regex.Match(string.Join(" ", parts), @"(\d+)\s+of\s+(\d+)");
        if (!match.Success)
        {
            return null;
        }
        return (int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
    }
}
