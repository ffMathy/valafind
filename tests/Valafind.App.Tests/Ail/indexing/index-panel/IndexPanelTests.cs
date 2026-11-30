// ail-derived-from: IndexPanel@a9126606200941ae
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia.Controls;
using Valafind.App.Tests.Headless;
using Xunit;

namespace Valafind.App.Tests.Ail;

[Collection(HeadlessUiDefinition.Name)]
public sealed class IndexPanelTests(HeadlessFixture fixture)
{
    private const string Phase1 = "Phase 1 · Frequently used";
    private const string Phase2Home = "Phase 2 · Home folder";
    private static readonly string[] StageNames = ["Documents", "Pictures", "Audio", "Video"];
    private static readonly Regex Percentage = new(@"^\d+%$");
    private static readonly Regex Count = new(@"(\d[\d,]*)\s*of\s*(\d[\d,]*)\+?");

    [Fact(DisplayName = "the panel shows while new files are indexed")]
    public Task ThePanelShowsWhileNewFilesAreIndexed() => AppHarness.RunAsync(fixture, async app =>
    {
        await app.StartAsync();
        await app.WaitUntilIndexedAsync();

        for (var i = 1; i <= 25; i++)
        {
            app.SaveText($"Notes/note-{i:00}.txt", $"Note {i}: {AppHarness.Unique()} about the garden, the shopping list and the week ahead.");
        }

        app.ShowLauncher();
        var window = app.LauncherWindow;

        var texts = await WaitForAsync(window, t => t.Contains(Phase1) && t.Contains("Stage 1 of 4"), TimeSpan.FromSeconds(60));

        Assert.Contains("Index", texts);
        Assert.Contains(Phase1, texts);
        Assert.Contains(Phase2Home, texts);
        Assert.Contains(texts, t => Percentage.IsMatch(t));
        Assert.Contains("Indexing in the background", texts);
        Assert.Contains("CPU", texts);
        Assert.Contains("Disk", texts);

        for (var n = 1; n <= 4; n++)
        {
            Assert.Contains($"Stage {n} of 4", texts);
            Assert.Contains(StageNames[n - 1], texts);
            Assert.NotNull(StageCount(texts, n));
        }

        // The Documents stage's done count grows as files are done.
        var first = StageCount(texts, 1)!.Value;
        var lowest = first.Done;
        var grew = false;
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < TimeSpan.FromSeconds(120))
        {
            var now = AppHarness.Texts(window).ToList();
            var count = now.Contains("Stage 1 of 4") ? StageCount(now, 1) : null;
            if (count is null)
            {
                break;
            }
            if (count.Value.Done < lowest)
            {
                lowest = count.Value.Done;
            }
            if (count.Value.Done > lowest)
            {
                grew = true;
                break;
            }
            await Task.Delay(10);
        }

        Assert.True(grew, "The Documents stage's done count did not grow while the panel showed.");

        AppHarness.SaveScreen(window, "the-panel-shows-while-new-files-are-indexed.png");
    });

    [Fact(DisplayName = "the panel gives way to \"Up to date\"")]
    public Task ThePanelGivesWayToUpToDate() => AppHarness.RunAsync(fixture, async app =>
    {
        await app.StartAsync();
        await app.WaitUntilIndexedAsync();

        for (var i = 1; i <= 5; i++)
        {
            app.SaveText($"Notes/later-{i}.txt", $"Later note {i}: {AppHarness.Unique()} on the trip to the coast.");
        }

        app.ShowLauncher();
        var window = app.LauncherWindow;

        await WaitForAsync(window, t => t.Contains(Phase1), TimeSpan.FromSeconds(60));

        await app.WaitUntilIndexedAsync();

        var texts = await WaitForAsync(
            window,
            t => !t.Contains(Phase1) && t.Contains("Up to date"),
            TimeSpan.FromSeconds(60));

        Assert.DoesNotContain(Phase1, texts);
        Assert.DoesNotContain(texts, t => t.StartsWith("Phase 2 · ", StringComparison.Ordinal));
        Assert.DoesNotContain("Indexing in the background", texts);
        Assert.DoesNotContain("Stage 1 of 4", texts);
        Assert.Contains("Up to date", texts);

        AppHarness.SaveScreen(window, "the-panel-gives-way-to-up-to-date.png");
    });

    [Fact(DisplayName = "pausing shows in the panel")]
    public Task PausingShowsInThePanel() => AppHarness.RunAsync(fixture, async app =>
    {
        await app.StartAsync();

        await app.SetPausedAsync(true);

        var window = app.LauncherWindow;
        var texts = await WaitForAsync(
            window,
            t => t.Contains("Paused by you") && Phase2Caption(t) is { } c && c.EndsWith("· paused", StringComparison.Ordinal),
            TimeSpan.FromSeconds(60));

        Assert.Contains("Paused by you", texts);
        var caption = Phase2Caption(texts);
        Assert.NotNull(caption);
        Assert.EndsWith("· paused", caption);

        AppHarness.SaveScreen(window, "pausing-shows-in-the-panel.png");
    });

    private static async Task<List<string>> WaitForAsync(Window window, Func<List<string>, bool> condition, TimeSpan timeout)
    {
        var clock = Stopwatch.StartNew();
        while (true)
        {
            var texts = AppHarness.Texts(window).ToList();
            if (condition(texts))
            {
                return texts;
            }
            if (clock.Elapsed > timeout)
            {
                Assert.Fail("Timed out; the window shows: " + string.Join(" | ", texts));
            }
            await Task.Delay(10);
        }
    }

    // The "done of total" of stage n, read from the texts between its "Stage n of 4" and the next stage.
    private static (int Done, int Total)? StageCount(List<string> texts, int n)
    {
        var start = texts.IndexOf($"Stage {n} of 4");
        if (start < 0)
        {
            return null;
        }
        var end = n < 4 ? texts.IndexOf($"Stage {n + 1} of 4") : -1;
        if (end < start)
        {
            end = Math.Min(texts.Count, start + 12);
        }
        var segment = string.Join(" ", texts.Skip(start + 1).Take(end - start - 1)
            .Where(t => !t.EndsWith("from the cloud", StringComparison.Ordinal)));
        var match = Count.Match(segment);
        if (!match.Success)
        {
            return null;
        }
        return (int.Parse(match.Groups[1].Value.Replace(",", "")), int.Parse(match.Groups[2].Value.Replace(",", "")));
    }

    // Phase 2's caption: the text after its name that carries "done of total · word".
    private static string? Phase2Caption(List<string> texts)
    {
        var start = texts.FindIndex(t => t.StartsWith("Phase 2 · ", StringComparison.Ordinal));
        if (start < 0)
        {
            return null;
        }
        return texts.Skip(start + 1).Take(6).FirstOrDefault(t => t.Contains(" · ", StringComparison.Ordinal) && Count.IsMatch(t));
    }
}
