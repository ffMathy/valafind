using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using Valafind.App.Services;
using Valafind.App.ViewModels;
using Valafind.App.Views;
using Valafind.App.Views.Common;
using Avalonia.VisualTree;
using Valafind.Core.Abstractions;
using Valafind.Core.Configuration;
using Xunit;

namespace Valafind.App.Tests.Headless;

/// <summary>
/// Renders the README and site screenshots (<c>docs/screenshots</c>): each launcher on a soft desktop backdrop, the
/// first-run screen of a build without the model, and the cover. They always render (so a broken layout fails here);
/// set <c>VALAFIND_DOCS_SCREENSHOT_DIR</c> to <c>docs/screenshots</c> to write the PNG files.
/// </summary>
[Collection(HeadlessUiDefinition.Name)]
public sealed class DocsScreenshotTests(HeadlessFixture fixture)
{
    private const string DirVariable = "VALAFIND_DOCS_SCREENSHOT_DIR";
    private const string Query = "where did we negotiate the deposit?";
    private const int ShotWidth = 1400;

    internal static readonly DateTimeOffset Now = new(2026, 11, 18, 14, 30, 0, TimeSpan.Zero);
    internal static readonly DateTimeOffset Modified = new(2026, 11, 18, 2, 3, 0, TimeSpan.Zero);

    internal sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    [Theory]
    [InlineData(UiFlavor.Windows, "windows-launcher.png")]
    [InlineData(UiFlavor.Mac, "macos-launcher.png")]
    [InlineData(UiFlavor.Linux, "linux-launcher.png")]
    public Task RendersLauncherScreenshot(UiFlavor flavor, string file) =>
        fixture.Session.Dispatch(() =>
        {
            var vm = Launcher(flavor);
            var (scale, top, bottom) = flavor switch
            {
                UiFlavor.Windows => (1.05, 70.0, 26.0),
                UiFlavor.Mac => (1.35, 60.0, 0.0),
                _ => (1.0, 64.0, 24.0),
            };
            var frame = Capture(Shot(LauncherView(flavor, vm, scale, top, bottom), Backdrop(flavor)));
            Assert.Equal(ShotWidth, frame.PixelSize.Width);
            Save(frame, file);
        }, TestContext.Current.CancellationToken);

    /// <summary>One description finds a photo, a video and a recording: the files are searched by what is in them,
    /// not by their names.</summary>
    [Fact]
    public Task RendersMediaScreenshot() =>
        fixture.Session.Dispatch(() =>
        {
            var frame = Capture(Shot(LauncherView(UiFlavor.Mac, MediaLauncher(UiFlavor.Mac), 1.35, 60, 0), Backdrop(UiFlavor.Mac)));
            Assert.Equal(ShotWidth, frame.PixelSize.Width);
            Save(frame, "media-search.png");
        }, TestContext.Current.CancellationToken);

    /// <summary>The deposit search while indexing is still under way: the yellow notice under the search box says the
    /// results may be incomplete.</summary>
    [Theory]
    [InlineData(UiFlavor.Windows, "indexing-notice-windows.png")]
    [InlineData(UiFlavor.Mac, "indexing-notice-macos.png")]
    [InlineData(UiFlavor.Linux, "indexing-notice-linux.png")]
    public Task RendersIncompleteNoticeScreenshot(UiFlavor flavor, string file) =>
        fixture.Session.Dispatch(() =>
        {
            var vm = Launcher(flavor);
            vm.UpdateStatus(DesignData.BusyStatus);
            Assert.True(vm.ShowIncompleteNotice);
            var (scale, top, bottom) = flavor switch
            {
                UiFlavor.Windows => (1.05, 70.0, 26.0),
                UiFlavor.Mac => (1.35, 60.0, 0.0),
                _ => (1.0, 64.0, 24.0),
            };
            var frame = Capture(Shot(LauncherView(flavor, vm, scale, top, bottom), Backdrop(flavor)));
            Assert.Equal(ShotWidth, frame.PixelSize.Width);
            SaveExtra(frame, file);
        }, TestContext.Current.CancellationToken);

    /// <summary>The index panel on its own (README, "Stays out of your way"): Phase 2 on its pictures, the documents
    /// done, and online-only files read through the cloud.</summary>
    [Fact]
    public Task RendersIndexPanelScreenshot() =>
        fixture.Session.Dispatch(() =>
        {
            var vm = Launcher(UiFlavor.Windows);
            vm.UpdateStatus(DesignData.PanelStatus);
            const double scale = 2;
            var content = Shot(LauncherView(UiFlavor.Windows, vm, 1.0, 70, 26), Backdrop(UiFlavor.Windows));
            var frame = Capture(content, scale);
            var panel = content.GetVisualDescendants().OfType<IndexPanelView>().Single(v => v.IsEffectivelyVisible);
            var at = panel.TranslatePoint(new Point(0, 0), content) ?? throw new InvalidOperationException("panel not laid out");
            const double pad = 14;
            var area = new PixelRect(
                (int)Math.Round((at.X - pad) * scale), (int)Math.Round((at.Y - pad) * scale),
                (int)Math.Round((panel.Bounds.Width + 2 * pad) * scale), (int)Math.Round((panel.Bounds.Height + 2 * pad) * scale));
            Save(Crop(frame, area), "indexing-pace.png");
        }, TestContext.Current.CancellationToken);

    private static Bitmap Crop(Bitmap frame, PixelRect area)
    {
        var stride = area.Width * 4;
        var buffer = System.Runtime.InteropServices.Marshal.AllocHGlobal(stride * area.Height);
        try
        {
            frame.CopyPixels(area, buffer, stride * area.Height, stride);
            return new Bitmap(PixelFormat.Bgra8888, AlphaFormat.Premul, buffer, area.Size, new Vector(96, 96), stride);
        }
        finally
        {
            System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer);
        }
    }

    [Fact]
    public Task RendersFirstRunScreenshot() =>
        fixture.Session.Dispatch(() =>
        {
            var vm = new LauncherViewModel(UiFlavor.Linux, new ValafindSettings(), new FixedTime(), static a => a(), "/home/alex",
                "/opt/valafind");
            vm.SetModelMissing("/home/alex/.local/share/valafind/models/embeddinggemma-2");
            vm.UpdateStatus(IndexStatus.Initial with { State = IndexingState.ModelUnavailable });
            var frame = Capture(Shot(LauncherView(UiFlavor.Linux, vm, 1.0, 64, 24), Backdrop(UiFlavor.Linux)));
            Assert.Equal(ShotWidth, frame.PixelSize.Width);
            Save(frame, "first-run.png");
        }, TestContext.Current.CancellationToken);

    [Fact]
    public Task RendersCover() =>
        fixture.Session.Dispatch(() =>
        {
            var small = Capture(Cover(Launcher(UiFlavor.Mac)));
            var large = Capture(Cover(Launcher(UiFlavor.Mac)), 2);
            Assert.Equal(new PixelSize(1280, 640), small.PixelSize);
            Assert.Equal(new PixelSize(2560, 1280), large.PixelSize);
            Save(small, "cover.png");
            Save(large, "cover@2x.png");
        }, TestContext.Current.CancellationToken);

    // ------------------------------------------------------------------ data

    /// <summary>The README story: an English question finds the landlord's e-mail and a Danish lease. The e-mail (top
    /// match) is selected, with the start of the mail in the preview; a photo of the deposit receipt shows its thumbnail.</summary>
    internal static LauncherViewModel Launcher(UiFlavor flavor, string query = Query)
    {
        var home = flavor switch
        {
            UiFlavor.Windows => @"C:\Users\alex",
            UiFlavor.Mac => "/Users/alex",
            _ => "/home/alex",
        };
        var sep = flavor == UiFlavor.Windows ? "\\" : "/";
        string Dir(params string[] parts) => home + sep + string.Join(sep, parts);

        var vm = new LauncherViewModel(flavor, new ValafindSettings(), new FixedTime(), static a => a(), home,
            flavor == UiFlavor.Windows ? @"C:\Users\alex\AppData\Local\Programs\Valafind" : "/opt/valafind");
        SearchResult[] results =
        [
            Hit(Dir("Mail"), "Re- Depositum.eml", FileKind.Mail, 319, 0.59f,
                "…Hi Alex, We can accept two months of deposit instead of three if you sign the 24-month term. The rest of the lease stays as in the draft…",
                "We can accept two months of deposit instead of three if you sign the 24-month term."),
            Hit(Dir("Documents", "Notes"), "2025-09-12 landlord call.md", FileKind.Text, 1_204, 0.50f,
                "# Call with the landlord, 12 Sep 2025 He confirmed the deposit comes back in full after the move-out inspection, per clause 7 of the lease…",
                "He confirmed the deposit comes back in full after the move-out inspection"),
            Hit(Dir("Pictures", "Lejlighed"), "Depositum_kvittering.jpg", FileKind.Image, 2_811_004, 0.45f, string.Empty),
            Hit(Dir("Documents", "Bolig"), "Lejekontrakt_Nørrebrogade_2024.txt", FileKind.Text, 8_930, 0.43f,
                "…Lejen udgør 13.000 kr. pr. måned og betales forud den 1. i hver måned. § 7. Depositum Lejer betaler et depositum svarende til tre måneders leje…",
                "Depositum"),
            Hit(Dir("Documents", "Finance"), "budget_2025.csv", FileKind.Spreadsheet, 2_417, 0.36f,
                "Category,Monthly,Notes Rent (Nørrebrogade),13000,Deposit paid separately (39000) Utilities,1150,Electricity and water…",
                "Deposit paid separately"),
            Hit(Dir("Work", "Board"), "q3-retention-notes.md", FileKind.Text, 3_022, 0.27f,
                "# Q3 board update — retention Customer retention fell in Q3. Monthly churn rose from 2.1 % to 2.8 %, mostly annual plans…"),
            Hit(Dir("Documents"), "travel-lisbon-2025.md", FileKind.Text, 1_877, 0.22f,
                "# Lisbon, May 2025 Flights booked for 14–19 May. Hotel in Alfama, near the Miradouro de Santa Luzia…"),
        ];
        vm.LoadSnapshot(query, results, TimeSpan.FromMilliseconds(flavor == UiFlavor.Linux ? 334 : 321));
        vm.UpdateStatus(DesignData.IdleStatus with { State = IndexingState.UpToDate, AllDone = 189_144, AllTotal = 189_144 });

        var photo = Photo();
        foreach (var item in vm.Results.Where(r => r.Kind == FileKind.Image))
            item.Thumbnail = photo;
        vm.Results.First(r => r.Kind == FileKind.Mail).ApplyPreview(new FilePreview(null,
            "Subject: Re: Depositum\nFrom: Henrik Larsen <henrik@example.com>\nTo: Alex <alex@example.com>\nDate: 2024-02-21 09:14 +01:00\n\n" +
            "Hi Alex,\n\nWe can accept two months of deposit instead of three if you sign the 24-month term. The rest of the lease " +
            "stays as in the draft we sent on 14 February.\n\nI will send the updated contract for signing this week, and the " +
            "keys can be handed over on 1 March.\n\nBest regards,\nHenrik Larsen\nBolig ApS",
            false));
        return vm;
    }

    internal const string MediaQuery = "our dog playing on the beach";

    /// <summary>Pictures, videos and recordings found by what is in them: none of the file names says "dog" or "beach".
    /// The top photo is selected and previewed; the video and the recording (waves and barking) rank among the
    /// photos.</summary>
    internal static LauncherViewModel MediaLauncher(UiFlavor flavor, string query = MediaQuery)
    {
        var home = flavor switch
        {
            UiFlavor.Windows => @"C:\Users\alex",
            UiFlavor.Mac => "/Users/alex",
            _ => "/home/alex",
        };
        var sep = flavor == UiFlavor.Windows ? "\\" : "/";
        string Dir(params string[] parts) => home + sep + string.Join(sep, parts);
        var camera = Dir("Pictures", "Camera Roll");
        var summer = Dir("Pictures", "2025", "Summer");
        var videos = Dir("Videos", "Summer 2025");
        var recordings = Dir("Documents", "Sound recordings");

        var vm = new LauncherViewModel(flavor, new ValafindSettings(), new FixedTime(), static a => a(), home,
            flavor == UiFlavor.Windows ? @"C:\Users\alex\AppData\Local\Programs\Valafind" : "/opt/valafind");
        var photos = new Dictionary<string, Action<SkiaSharp.SKCanvas>>
        {
            ["IMG_20250712_163045.jpg"] = c => Beach(c, dog: true, evening: false),
            ["PXL_20250713_193318.jpg"] = c => Beach(c, dog: true, evening: true),
            ["DSC00417.jpg"] = c => Beach(c, dog: false, evening: false),
            ["IMG_20240802_101522.jpg"] = c => Park(c),
        };
        SearchResult[] results =
        [
            Hit(camera, "IMG_20250712_163045.jpg", FileKind.Image, 4_118_302, 0.61f, string.Empty),
            Hit(videos, "VID_20250712_170211.mp4", FileKind.Video, 286_904_117, 0.55f, string.Empty),
            Hit(camera, "PXL_20250713_193318.jpg", FileKind.Image, 3_702_844, 0.51f, string.Empty),
            Hit(recordings, "Recording 2025-07-12 16.58.m4a", FileKind.Audio, 3_911_420, 0.46f, string.Empty),
            Hit(summer, "DSC00417.jpg", FileKind.Image, 6_220_913, 0.40f, string.Empty),
            Hit(videos, "GX010233.MP4", FileKind.Video, 1_104_377_002, 0.36f, string.Empty),
            Hit(summer, "IMG_20240802_101522.jpg", FileKind.Image, 3_330_118, 0.30f, string.Empty),
        ];
        vm.LoadSnapshot(query, results, TimeSpan.FromMilliseconds(flavor == UiFlavor.Linux ? 296 : 281));
        vm.UpdateStatus(DesignData.IdleStatus with { State = IndexingState.UpToDate, AllDone = 189_144, AllTotal = 189_144 });
        foreach (var item in vm.Results.Where(r => r.Kind == FileKind.Image))
        {
            var draw = photos[item.FileName];
            item.Thumbnail = StoreListingScreenshotTests.Picture(draw, FilePreviewService.ThumbnailSide, fill: true);
            if (item == vm.Results[0])
                item.ApplyPreview(new FilePreview(StoreListingScreenshotTests.Picture(draw, 640, fill: false), null, false));
        }
        return vm;
    }

    /// <summary>A beach on a summer day (or at sunset): sky, sea, sand, and a golden dog running after a red ball.</summary>
    private static void Beach(SkiaSharp.SKCanvas c, bool dog, bool evening)
    {
        static SkiaSharp.SKPaint Paint(SkiaSharp.SKColor color) => new() { Color = color, IsAntialias = true };
        void Vertical(float top, float bottom, SkiaSharp.SKColor a, SkiaSharp.SKColor b)
        {
            using var p = new SkiaSharp.SKPaint
            {
                Shader = SkiaSharp.SKShader.CreateLinearGradient(new(0, top), new(0, bottom), [a, b], SkiaSharp.SKShaderTileMode.Clamp),
            };
            c.DrawRect(0, top, 1200, bottom - top, p);
        }
        if (evening)
            Vertical(0, 430, new SkiaSharp.SKColor(0x4B, 0x4F, 0x8C), new SkiaSharp.SKColor(0xF6, 0xA0, 0x6B));
        else
            Vertical(0, 430, new SkiaSharp.SKColor(0x5A, 0xA9, 0xEE), new SkiaSharp.SKColor(0xD3, 0xEC, 0xFB));
        using (var sun = Paint(evening ? new SkiaSharp.SKColor(0xFF, 0xD0, 0x8A) : new SkiaSharp.SKColor(0xFF, 0xF3, 0xC4)))
            c.DrawCircle(evening ? 860 : 980, evening ? 400 : 120, evening ? 90 : 62, sun);
        Vertical(400, 560, evening ? new SkiaSharp.SKColor(0x3E, 0x6C, 0x9A) : new SkiaSharp.SKColor(0x1E, 0x7F, 0xC2),
            evening ? new SkiaSharp.SKColor(0x6F, 0x95, 0xB5) : new SkiaSharp.SKColor(0x3E, 0xB6, 0xD6));
        using (var foam = Paint(new SkiaSharp.SKColor(0xFF, 0xFF, 0xFF, 0xB0)))
        {
            using var wave = new SkiaSharp.SKPath();
            wave.MoveTo(0, 560);
            for (var x = 0; x <= 1200; x += 100)
                wave.QuadTo(x + 50, 538, x + 100, 560);
            wave.LineTo(1200, 580);
            wave.LineTo(0, 580);
            wave.Close();
            c.DrawPath(wave, foam);
        }
        Vertical(570, 900, evening ? new SkiaSharp.SKColor(0xD9, 0xB3, 0x8C) : new SkiaSharp.SKColor(0xF1, 0xD9, 0xA8),
            evening ? new SkiaSharp.SKColor(0xB8, 0x8E, 0x66) : new SkiaSharp.SKColor(0xE0, 0xBE, 0x83));
        using (var wet = Paint(new SkiaSharp.SKColor(0x8A, 0x6A, 0x40, 0x30)))
            c.DrawRect(0, 572, 1200, 34, wet);
        if (!dog)
        {
            // An umbrella and a towel.
            using var pole = Paint(new SkiaSharp.SKColor(0x6B, 0x5B, 0x4B));
            c.DrawRect(696, 470, 8, 300, pole);
            using var canopy = Paint(new SkiaSharp.SKColor(0xE8, 0x4A, 0x3C));
            using var arc = new SkiaSharp.SKPath();
            arc.MoveTo(520, 500); arc.QuadTo(700, 360, 880, 500); arc.Close();
            c.DrawPath(arc, canopy);
            using var towel = Paint(new SkiaSharp.SKColor(0x2F, 0x9E, 0x8F));
            c.DrawRoundRect(new SkiaSharp.SKRoundRect(new SkiaSharp.SKRect(420, 720, 760, 800), 8, 8), towel);
            return;
        }
        Dog(c, evening ? 380 : 300, evening ? 560 : 520, evening ? 0.85f : 1.0f);
        using var ball = Paint(new SkiaSharp.SKColor(0xE0, 0x2B, 0x2B));
        c.DrawCircle(evening ? 760 : 840, evening ? 730 : 715, evening ? 20 : 26, ball);
    }

    /// <summary>A park lawn under trees: the near miss.</summary>
    private static void Park(SkiaSharp.SKCanvas c)
    {
        using var sky = new SkiaSharp.SKPaint
        {
            Shader = SkiaSharp.SKShader.CreateLinearGradient(new(0, 0), new(0, 500),
                [new SkiaSharp.SKColor(0x8C, 0xC4, 0xEE), new SkiaSharp.SKColor(0xE2, 0xF1, 0xFB)], SkiaSharp.SKShaderTileMode.Clamp),
        };
        c.DrawRect(0, 0, 1200, 520, sky);
        using var grass = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x6D, 0xA8, 0x4A), IsAntialias = true };
        c.DrawRect(0, 500, 1200, 400, grass);
        using var crown = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x3C, 0x7A, 0x3A), IsAntialias = true };
        using var trunk = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x6B, 0x4A, 0x2E), IsAntialias = true };
        foreach (var x in new[] { 160f, 980f })
        {
            c.DrawRect(x - 14, 360, 28, 170, trunk);
            c.DrawCircle(x, 320, 120, crown);
        }
        Dog(c, 420, 560, 0.95f);
    }

    /// <summary>A golden dog mid-stride, facing right; (x, y) is the top left of its body.</summary>
    private static void Dog(SkiaSharp.SKCanvas c, float x, float y, float s)
    {
        c.Save();
        c.Translate(x, y);
        c.Scale(s);
        using var shadow = new SkiaSharp.SKPaint
        {
            Color = new SkiaSharp.SKColor(0, 0, 0, 0x38), IsAntialias = true,
            MaskFilter = SkiaSharp.SKMaskFilter.CreateBlur(SkiaSharp.SKBlurStyle.Normal, 10),
        };
        c.DrawOval(170, 240, 190, 18, shadow);
        using var fur = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0xD8, 0x9A, 0x4E), IsAntialias = true };
        using var dark = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0xB5, 0x76, 0x34), IsAntialias = true };
        using var limb = new SkiaSharp.SKPaint
        {
            Color = new SkiaSharp.SKColor(0xC8, 0x88, 0x40), IsAntialias = true, StrokeWidth = 26, StrokeCap = SkiaSharp.SKStrokeCap.Round,
            Style = SkiaSharp.SKPaintStyle.Stroke,
        };
        // Legs in a gallop, the far ones darker.
        limb.Color = new SkiaSharp.SKColor(0xB5, 0x76, 0x34);
        c.DrawLine(90, 120, 20, 205, limb);
        c.DrawLine(270, 115, 340, 200, limb);
        limb.Color = new SkiaSharp.SKColor(0xC8, 0x88, 0x40);
        c.DrawLine(110, 125, 60, 225, limb);
        c.DrawLine(250, 120, 300, 228, limb);
        // Tail up.
        using var tail = new SkiaSharp.SKPaint
        {
            Color = new SkiaSharp.SKColor(0xD8, 0x9A, 0x4E), IsAntialias = true, StrokeWidth = 22, StrokeCap = SkiaSharp.SKStrokeCap.Round,
            Style = SkiaSharp.SKPaintStyle.Stroke,
        };
        using (var t = new SkiaSharp.SKPath())
        {
            t.MoveTo(40, 70); t.QuadTo(-10, 40, -20, -20);
            c.DrawPath(t, tail);
        }
        // Body, neck and head.
        c.DrawRoundRect(new SkiaSharp.SKRoundRect(new SkiaSharp.SKRect(20, 40, 320, 150), 55, 55), fur);
        using (var neck = new SkiaSharp.SKPath())
        {
            neck.MoveTo(250, 60); neck.LineTo(320, -10); neck.LineTo(370, 20); neck.LineTo(320, 120); neck.Close();
            c.DrawPath(neck, fur);
        }
        c.DrawCircle(350, -10, 52, fur);
        c.DrawRoundRect(new SkiaSharp.SKRoundRect(new SkiaSharp.SKRect(360, -10, 440, 34), 20, 20), fur);
        using (var ear = new SkiaSharp.SKPath())
        {
            ear.MoveTo(318, -48); ear.QuadTo(290, -10, 300, 40); ear.QuadTo(330, 20, 340, -40); ear.Close();
            c.DrawPath(ear, dark);
        }
        using var ink = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x2A, 0x1E, 0x14), IsAntialias = true };
        c.DrawCircle(372, -22, 7, ink);
        c.DrawCircle(436, 4, 10, ink);
        using var tongue = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0xE5, 0x6B, 0x7A), IsAntialias = true };
        c.DrawOval(410, 40, 12, 18, tongue);
        c.Restore();
    }

    internal static SearchResult Hit(string dir, string name, FileKind kind, long size, float score, string snippet,
        string? highlight = null)
    {
        var sep = dir.Contains('\\') ? "\\" : "/";
        var spans = new List<TextSpan>();
        if (highlight is not null && snippet.IndexOf(highlight, StringComparison.Ordinal) is var i and >= 0)
            spans.Add(new TextSpan(i, highlight.Length));
        return new SearchResult(dir + sep + name, name, dir, kind, Modified, size, score, snippet, spans);
    }

    /// <summary>A phone photo of a paper receipt on a wooden table. Decoded like real pictures, so the thumbnail is the real thing.</summary>
    internal static Bitmap Photo()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "valafind-docs-" + Guid.NewGuid().ToString("N") + ".png");
        using (var bitmap = new SkiaSharp.SKBitmap(720, 720))
        {
            using (var canvas = new SkiaSharp.SKCanvas(bitmap))
            {
                using var wood = new SkiaSharp.SKPaint
                {
                    Shader = SkiaSharp.SKShader.CreateLinearGradient(new(0, 0), new(720, 720),
                        [new SkiaSharp.SKColor(0xA8, 0x74, 0x4A), new SkiaSharp.SKColor(0x7A, 0x4E, 0x2C)], SkiaSharp.SKShaderTileMode.Clamp),
                };
                canvas.DrawRect(0, 0, 720, 720, wood);
                using var grain = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x5E, 0x3A, 0x1E, 0x40), StrokeWidth = 3, IsAntialias = true };
                for (var y = 20; y < 720; y += 46)
                    canvas.DrawLine(0, y, 720, y + 30, grain);
                canvas.RotateDegrees(-8, 360, 360);
                using var shadow = new SkiaSharp.SKPaint
                {
                    Color = new SkiaSharp.SKColor(0, 0, 0, 0x55), IsAntialias = true,
                    MaskFilter = SkiaSharp.SKMaskFilter.CreateBlur(SkiaSharp.SKBlurStyle.Normal, 14),
                };
                canvas.DrawRect(214, 84, 300, 580, shadow);
                using var paper = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0xFB, 0xF8, 0xF1), IsAntialias = true };
                canvas.DrawRect(200, 70, 300, 580, paper);
                using var ink = new SkiaSharp.SKPaint { Color = new SkiaSharp.SKColor(0x55, 0x55, 0x5C), IsAntialias = true };
                canvas.DrawRect(250, 110, 200, 26, ink);
                var rnd = new Random(3);
                for (var y = 180; y < 520; y += 34)
                {
                    canvas.DrawRect(232, y, 110 + rnd.Next(0, 60), 12, ink);
                    canvas.DrawRect(420, y, 50, 12, ink);
                }
                canvas.DrawRect(232, 548, 236, 4, ink);
                canvas.DrawRect(232, 572, 120, 20, ink);
                canvas.DrawRect(392, 572, 76, 20, ink);
            }
            using var data = bitmap.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes(path, data.ToArray());
        }
        try
        {
            return FilePreviewService.Decode(path, FilePreviewService.ThumbnailSide, fill: true, CancellationToken.None)!;
        }
        finally
        {
            File.Delete(path);
        }
    }

    // ------------------------------------------------------------------ composition

    internal static Control LauncherView(UiFlavor flavor, LauncherViewModel vm, double scale, double top, double bottom)
    {
        var view = LauncherWindow.CreateView(flavor);
        view.DataContext = vm;
        return new LayoutTransformControl
        {
            LayoutTransform = new ScaleTransform(scale, scale),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, top, 0, bottom),
            Child = view,
        };
    }

    private static Panel Shot(Control content, IBrush[] backdrop)
    {
        var panel = new Panel { Width = ShotWidth, ClipToBounds = true };
        foreach (var layer in backdrop)
            panel.Children.Add(new Rectangle { Fill = layer });
        panel.Children.Add(content);
        return panel;
    }

    /// <summary>A blurred desktop: a base gradient plus a few soft colour blobs.</summary>
    internal static IBrush[] Backdrop(UiFlavor flavor)
    {
        static LinearGradientBrush Linear(string a, string b) => new()
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse(a), 0), new GradientStop(Color.Parse(b), 1) },
        };
        static RadialGradientBrush Blob(double x, double y, double radius, string color) => new()
        {
            Center = new RelativePoint(x, y, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(x, y, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(radius, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(radius, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse(color), 0),
                new GradientStop(Color.Parse("#00" + color[^6..]), 1),
            },
        };
        return flavor switch
        {
            UiFlavor.Windows =>
            [
                Linear("#DCE7F4", "#A9C3E4"),
                Blob(0.12, 0.08, 0.45, "#CCF2F6FB"),
                Blob(0.72, 0.15, 0.40, "#998FA9C9"),
                Blob(0.85, 0.9, 0.50, "#CC9DB9E2"),
            ],
            UiFlavor.Mac =>
            [
                Linear("#D9D6D0", "#C4CDD6"),
                Blob(0.1, 0.1, 0.45, "#CCECE9E3"),
                Blob(0.45, 0.05, 0.35, "#99A8B2BD"),
                Blob(0.9, 0.15, 0.45, "#B3D3DBE2"),
                Blob(0.15, 0.95, 0.5, "#B3E5DDD3"),
            ],
            _ =>
            [
                Linear("#2C557E", "#1B3550"),
                Blob(0.2, 0.1, 0.5, "#663C6C99"),
                Blob(0.85, 0.85, 0.45, "#80142A40"),
            ],
        };
    }

    /// <summary>The cover: logo, tagline and badges on the left, the macOS launcher running off the right edge.</summary>
    private static Control Cover(LauncherViewModel vm)
    {
        var blue = Color.Parse("#0A7CFF");
        var ink = new SolidColorBrush(Color.Parse("#14161A"));
        var font = new FontFamily("fonts:Inter#Inter");
        using var logoStream = AssetLoader.Open(new Uri("avares://Valafind/Assets/valafind.png"));
        var logo = new Bitmap(logoStream);

        Border Badge(string strong, string rest) => new()
        {
            Background = Brushes.White,
            CornerRadius = new CornerRadius(19),
            Padding = new Thickness(14, 8),
            BoxShadow = BoxShadows.Parse("0 1 3 0 #14000000"),
            Child = new TextBlock
            {
                FontFamily = font,
                FontSize = 17,
                FontWeight = FontWeight.SemiBold,
                Foreground = ink,
                Inlines =
                {
                    new Avalonia.Controls.Documents.Run(strong) { Foreground = new SolidColorBrush(blue), FontWeight = FontWeight.Bold },
                    new Avalonia.Controls.Documents.Run(rest),
                },
            },
        };

        var left = new StackPanel
        {
            Margin = new Thickness(72, 110, 0, 0),
            Width = 500,
            HorizontalAlignment = HorizontalAlignment.Left,
            Spacing = 0,
            Children =
            {
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 24,
                    Children =
                    {
                        new Image { Source = logo, Width = 96, Height = 96 },
                        new TextBlock
                        {
                            Text = "Valafind", FontFamily = font, FontSize = 76, FontWeight = FontWeight.Bold, Foreground = ink,
                            LetterSpacing = -2.5, VerticalAlignment = VerticalAlignment.Center,
                        },
                    },
                },
                new TextBlock
                {
                    Margin = new Thickness(0, 34, 0, 0), FontFamily = font, FontSize = 40, FontWeight = FontWeight.Bold, Foreground = ink,
                    LetterSpacing = -1, LineHeight = 46, TextWrapping = TextWrapping.Wrap,
                    Inlines =
                    {
                        new Avalonia.Controls.Documents.Run("Find files by what they "),
                        new Avalonia.Controls.Documents.Run("mean") { Foreground = new SolidColorBrush(blue) },
                        new Avalonia.Controls.Documents.Run(", not what they're called."),
                    },
                },
                new TextBlock
                {
                    Margin = new Thickness(0, 22, 0, 0), FontFamily = font, FontSize = 21, Foreground = new SolidColorBrush(Color.Parse("#5B606A")),
                    LineHeight = 32, TextWrapping = TextWrapping.Wrap,
                    Text = "Semantic search for documents, photos, audio and video. Runs entirely on your computer, on Windows, macOS and Linux.",
                },
                new StackPanel
                {
                    Margin = new Thickness(0, 26, 0, 0), Orientation = Orientation.Horizontal, Spacing = 10,
                    Children = { Badge("100%", " local"), Badge(string.Empty, "Docs, photos, audio, video"), Badge(string.Empty, "Open source") },
                },
            },
        };

        var view = LauncherWindow.CreateView(UiFlavor.Mac);
        view.DataContext = vm;
        var launcher = new Canvas
        {
            Children = { view },
        };
        Canvas.SetLeft(view, 556);
        Canvas.SetTop(view, 46);

        var cover = new Panel
        {
            Width = 1280,
            Height = 640,
            ClipToBounds = true,
            Children =
            {
                new Rectangle { Fill = new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                    GradientStops = { new GradientStop(Color.Parse("#FBFBFD"), 0), new GradientStop(Color.Parse("#E6EBF4"), 0.6), new GradientStop(Color.Parse("#C9D6EA"), 1) },
                } },
                launcher,
                left,
            },
        };
        return cover;
    }

    /// <summary>Renders <paramref name="content"/> at its own size times <paramref name="scale"/>. It sits on a canvas in a
    /// small window, so it is not clipped to the headless screen (1920 × 1080). A larger scale goes through a layout
    /// transform rendered at 96 DPI: rendering at a higher DPI drops text and lays nested views out at the wrong size.</summary>
    internal static RenderTargetBitmap Capture(Control content, double scale = 1)
    {
        Control root = scale == 1
            ? content
            : new LayoutTransformControl { LayoutTransform = new ScaleTransform(scale, scale), Child = content };
        var window = new Window
        {
            RequestedThemeVariant = ThemeVariant.Light,
            Width = 200,
            Height = 200,
            Content = new Canvas { Children = { root } },
        };
        window.Show();
        try
        {
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            var size = root.Bounds.Size;
            var bitmap = new RenderTargetBitmap(new PixelSize((int)Math.Round(size.Width), (int)Math.Round(size.Height)));
            bitmap.Render(root);
            return bitmap;
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Screenshots for review that the README and site don't use: written only when
    /// <c>VALAFIND_EXTRA_SCREENSHOT_DIR</c> is set.</summary>
    private static void SaveExtra(Bitmap frame, string name)
    {
        var dir = Environment.GetEnvironmentVariable("VALAFIND_EXTRA_SCREENSHOT_DIR");
        if (string.IsNullOrWhiteSpace(dir))
            return;
        Directory.CreateDirectory(dir);
        using var file = File.Create(System.IO.Path.Combine(dir, name));
        frame.Save(file, new PngBitmapEncoderOptions());
    }

    private static void Save(Bitmap frame, string name)
    {
        var dir = Environment.GetEnvironmentVariable(DirVariable);
        if (string.IsNullOrWhiteSpace(dir))
            return;
        Directory.CreateDirectory(dir);
        using var file = File.Create(System.IO.Path.Combine(dir, name));
        frame.Save(file, new PngBitmapEncoderOptions());
    }
}
