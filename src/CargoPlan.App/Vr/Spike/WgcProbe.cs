using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CargoPlan.App.Settings;
using CargoPlan.App.Win32;
using Windows.Graphics.Capture;

namespace CargoPlan.App.Vr.Spike;

/// <summary>
/// S14.7 spike: G1 (alpha), G4 (cursor, cloak), G5 (border), G6 (frames at rest) on the live overlay, after its first frame,
/// with CARGOPLAN_S147_PROBE = an output folder. Everything on the UI thread; WGC reads on its own device. Ends the app.
/// </summary>
internal static partial class WgcProbe
{
    public const string Variable = "CARGOPLAN_S147_PROBE";

    private static StreamWriter? _log;

    [LibraryImport("user32.dll", EntryPoint = "SetCursorPos")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCursor(int x, int y);

    public static void Attach(Window overlay, SettingsSession session)
    {
        if (Environment.GetEnvironmentVariable(Variable) is not { Length: > 0 } folder)
        {
            return;
        }

        async void Run(object? sender, EventArgs e)
        {
            overlay.ContentRendered -= Run;
            Directory.CreateDirectory(folder);
            _log = new StreamWriter(System.IO.Path.Combine(folder, "probe.log"), append: false) { AutoFlush = true };
            try
            {
                var only = Environment.GetEnvironmentVariable("CARGOPLAN_S147_ONLY") ?? "g1,g4,g5,g6";
                Log($"probe start, windows {Environment.OSVersion.Version}, only={only}");
                await Delay(2000);
                if (only.Contains("g1", StringComparison.Ordinal))
                {
                    await G1Synthetic(folder);
                    await G1Overlay(overlay, session, folder);
                }

                if (only.Contains("gs", StringComparison.Ordinal))
                {
                    await G1Screen(overlay, session, folder, 0.06);
                    await G1Screen(overlay, session, folder, 0.30);
                }

                if (only.Contains("g4", StringComparison.Ordinal))
                {
                    await G4(overlay);
                }

                if (only.Contains("g5", StringComparison.Ordinal))
                {
                    await G5(overlay, folder);
                }

                if (only.Contains("g6", StringComparison.Ordinal))
                {
                    await G6(overlay);
                }

                Log("probe end");
            }
            catch (Exception error)
            {
                Log($"probe failed: {error}");
            }
            finally
            {
                _log.Dispose();
                Application.Current.Shutdown();
            }
        }

        overlay.ContentRendered += Run;
    }

    private static void Log(string line) => _log?.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{DateTime.Now:HH:mm:ss.fff} {line}"));

    private static Task Delay(int ms) => Task.Delay(ms);

    private static nint Handle(Window w) => new WindowInteropHelper(w).Handle;

    private static (int X, int Y, int Width, int Height) Bounds(Window w)
    {
        using var physical = NativeMethods.PhysicalPixelsScope.Enter();
        return NativeMethods.GetWindowBounds(Handle(w)) ?? throw new InvalidOperationException("no bounds");
    }

    private static void Cursor(int x, int y)
    {
        using var physical = NativeMethods.PhysicalPixelsScope.Enter();
        SetCursor(x, y);
    }

    // ---- shots ---------------------------------------------------------------------------------------------------

    /// <summary>RenderTargetBitmap of the window at its physical size: Pbgra32, premultiplied, true alpha.</summary>
    private static byte[] Rtb(Window w, int width, int height)
    {
        var dpi = NativeMethods.GetDpiForWindow(Handle(w));
        var bitmap = new RenderTargetBitmap(width, height, dpi, dpi, PixelFormats.Pbgra32);
        bitmap.Render(w);
        var bytes = new byte[width * height * 4];
        bitmap.CopyPixels(bytes, width * 4, 0);
        return bytes;
    }

    private static byte[] PrintWindowBgra(Window w)
    {
        var capture = new WindowCapture(Handle(w));
        var shot = capture.Capture(new VrCaptureRequest(VrFrameStyle.None, (x, y) => new VrFrame(x, y)));
        capture.Release();
        var rgba = shot.Frame?.Rgba ?? throw new InvalidOperationException($"PrintWindow: {shot.Kind}");
        var bgra = new byte[rgba.Length];
        for (var i = 0; i < rgba.Length; i += 4)
        {
            (bgra[i], bgra[i + 1], bgra[i + 2], bgra[i + 3]) = (rgba[i + 2], rgba[i + 1], rgba[i], rgba[i + 3]);
        }

        return bgra;
    }

    private static (byte[] Bgra, int Width, int Height) Wgc(Window w, bool cursor = false)
    {
        using var source = new WgcSource(Handle(w), cursor);
        using var frame = source.Wait(TimeSpan.FromSeconds(2)) ?? throw new InvalidOperationException("WGC: no frame in 2 s");
        Log(string.Create(CultureInfo.InvariantCulture, $"  wgc item {source.ItemSize.Width}×{source.ItemSize.Height}, content {frame.ContentSize.Width}×{frame.ContentSize.Height}, arrived {source.Arrived}"));
        return source.Read(frame);
    }

    private static void Png(byte[] bgra, int width, int height, string path)
    {
        var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, bgra, width * 4);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(source));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    // ---- comparison ----------------------------------------------------------------------------------------------

    private static int Distance(byte[] a, byte[] b, int i) =>
        Math.Max(Math.Max(Math.Abs(a[i] - b[i]), Math.Abs(a[i + 1] - b[i + 1])), Math.Max(Math.Abs(a[i + 2] - b[i + 2]), Math.Abs(a[i + 3] - b[i + 3])));

    private static string Compare(string name, byte[] truth, byte[] other, bool[]? mask = null)
    {
        int count = 0, within = 0, max = 0;
        for (var p = 0; p < truth.Length / 4; p++)
        {
            if (mask is not null && !mask[p])
            {
                continue;
            }

            count++;
            var d = Distance(truth, other, p * 4);
            max = Math.Max(max, d);
            if (d <= 2)
            {
                within++;
            }
        }

        var line = string.Create(CultureInfo.InvariantCulture, $"  {name}: {within} of {count} within ≤ 2 = {100.0 * within / Math.Max(1, count):F2} %, max {max}");
        Log(line);
        return line;
    }

    /// <summary>Premultiplied or straight: for half-transparent truth pixels, which form does the other picture's colour match?</summary>
    private static void AlphaForm(string name, byte[] truth, byte[] other)
    {
        int n = 0, premultiplied = 0, straight = 0;
        for (var i = 0; i < truth.Length; i += 4)
        {
            var a = truth[i + 3];
            if (a is < 16 or > 239 || Math.Abs(other[i + 3] - a) > 2)
            {
                continue;
            }

            n++;
            var pre = Math.Max(Math.Abs(other[i] - truth[i]), Math.Max(Math.Abs(other[i + 1] - truth[i + 1]), Math.Abs(other[i + 2] - truth[i + 2])));
            int S(int c) => Math.Min(255, (int)Math.Round(c * 255.0 / a));
            var str = Math.Max(Math.Abs(other[i] - S(truth[i])), Math.Max(Math.Abs(other[i + 1] - S(truth[i + 1])), Math.Abs(other[i + 2] - S(truth[i + 2]))));
            premultiplied += pre <= 2 ? 1 : 0;
            straight += str <= 2 ? 1 : 0;
        }

        Log($"  {name} alpha form over {n} half-transparent pixels (16..239, same alpha ±2): premultiplied {premultiplied}, straight {straight}");
    }

    private static void Histogram(string name, byte[] bgra)
    {
        var bins = new int[5];
        for (var i = 3; i < bgra.Length; i += 4)
        {
            bins[bgra[i] switch { 0 => 0, < 64 => 1, < 192 => 2, < 255 => 3, _ => 4 }]++;
        }

        Log($"  {name} alpha: 0={bins[0]} 1-63={bins[1]} 64-191={bins[2]} 192-254={bins[3]} 255={bins[4]}");
    }

    // ---- G1 ------------------------------------------------------------------------------------------------------

    private static async Task G1Synthetic(string folder)
    {
        Log("G1 synthetic: 50 % white, opaque red, empty");
        var canvas = new Canvas();
        var half = new Rectangle { Width = 100, Height = 100, Fill = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF)) };
        var red = new Rectangle { Width = 100, Height = 100, Fill = Brushes.Red };
        Canvas.SetLeft(half, 0);
        Canvas.SetLeft(red, 110);
        canvas.Children.Add(half);
        canvas.Children.Add(red);
        var window = new Window
        {
            AllowsTransparency = true,
            WindowStyle = WindowStyle.None,
            Background = Brushes.Transparent,
            Topmost = true,
            ShowActivated = false,
            ShowInTaskbar = false,
            Width = 320,
            Height = 100,
            Left = 200,
            Top = 200,
            Content = canvas,
        };
        window.Show();
        await Delay(1500);
        var (_, _, w, h) = Bounds(window);
        var rtb = Rtb(window, w, h);
        var pw = PrintWindowBgra(window);
        var (wgc, ww, wh) = Wgc(window);
        Log(string.Create(CultureInfo.InvariantCulture, $"  bounds {w}×{h}, wgc {ww}×{wh}"));
        void Sample(string what, int x, int y)
        {
            var i = ((y * w) + x) * 4;
            string Px(byte[] b, int bw) => b.Length >= ((y * bw) + x + 1) * 4 ? $"{b[((y * bw) + x) * 4 + 2]:X2}{b[((y * bw) + x) * 4 + 1]:X2}{b[((y * bw) + x) * 4]:X2} A{b[((y * bw) + x) * 4 + 3]:X2}" : "-";
            Log($"  {what} @({x},{y}): rtb {Px(rtb, w)}  wgc {Px(wgc, ww)}  printWindow {Px(pw, w)}");
            _ = i;
        }

        var scale = w / 320.0;
        Sample("50 % white", (int)(50 * scale), (int)(50 * scale));
        Sample("red", (int)(160 * scale), (int)(50 * scale));
        Sample("empty", (int)(260 * scale), (int)(50 * scale));
        if (ww == w && wh == h)
        {
            Compare("synthetic wgc vs rtb", rtb, wgc);
            Compare("synthetic printWindow vs rtb", rtb, pw);
        }

        Png(rtb, w, h, System.IO.Path.Combine(folder, "g1-synthetic-rtb.png"));
        Png(wgc, ww, wh, System.IO.Path.Combine(folder, "g1-synthetic-wgc.png"));
        window.Close();
    }

    // Source: https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setwindowpos
    [LibraryImport("user32.dll", EntryPoint = "SetWindowPos")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowPos(nint hwnd, nint insertAfter, int x, int y, int cx, int cy, uint flags);

    private const uint SWP_NOSIZE = 0x1;
    private const uint SWP_NOMOVE = 0x2;
    private const uint SWP_NOACTIVATE = 0x10;

    private static unsafe byte[] Screen(int x, int y, int w, int h)
    {
        using var physical = NativeMethods.PhysicalPixelsScope.Enter();
        var section = NativeMethods.CreateTopDownDib(w, h, out var bits);
        var screen = NativeMethods.GetDC(0);
        var dc = NativeMethods.CreateCompatibleDC(screen);
        var old = NativeMethods.SelectObject(dc, section);
        const uint SRCCOPY = 0x00CC0020;
        const uint CAPTUREBLT = 0x40000000;
        NativeMethods.BitBlt(dc, 0, 0, w, h, screen, x, y, SRCCOPY | CAPTUREBLT);
        NativeMethods.GdiFlush();
        var bytes = new Span<byte>((void*)bits, w * h * 4).ToArray();
        NativeMethods.SelectObject(dc, old);
        NativeMethods.DeleteDC(dc);
        NativeMethods.ReleaseDC(0, screen);
        NativeMethods.DeleteObject(section);
        return bytes;
    }

    /// <summary>
    /// The truth from the screen: the overlay over a black and over a white window right below it. Over black the screen
    /// shows the premultiplied colour; white minus black is (1 − alpha) × 255 per channel.
    /// </summary>
    private static async Task G1Screen(Window overlay, SettingsSession session, string folder, double holo)
    {
        Cursor(5, 5);
        var original = session.Current.HoloOpacity;
        session.ChangeHoloOpacity(holo);
        const double Pad = 20;
        var backdrop = new Window
        {
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            Background = Brushes.Black,
            Topmost = true,
            ShowActivated = false,
            ShowInTaskbar = false,
            Left = overlay.Left - Pad,
            Top = overlay.Top - Pad,
            Width = overlay.ActualWidth + (2 * Pad),
            Height = overlay.ActualHeight + (2 * Pad),
        };
        backdrop.Show();
        SetWindowPos(Handle(backdrop), Handle(overlay), 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        await Delay(1500);
        var (x, y, w, h) = Bounds(overlay);
        var black = Screen(x, y, w, h);
        var (wgc, ww, wh) = Wgc(overlay);
        backdrop.Background = Brushes.White;
        await Delay(800);
        var white = Screen(x, y, w, h);
        backdrop.Background = Brushes.Black;
        await Delay(800);
        var black2 = Screen(x, y, w, h);
        backdrop.Close();
        session.ChangeHoloOpacity(original);

        var stable = 0;
        for (var p = 0; p < w * h; p++)
        {
            stable += Distance(black, black2, p * 4) <= 2 ? 1 : 0;
        }

        Log(string.Create(CultureInfo.InvariantCulture, $"G1 screen truth, holo {holo}: bounds {w}×{h}, wgc {ww}×{wh}, black twice same (≤ 2) {100.0 * stable / (w * h):F2} %"));
        if (ww != w || wh != h)
        {
            return;
        }

        var truth = new byte[w * h * 4];
        for (var i = 0; i < truth.Length; i += 4)
        {
            var through = ((white[i] - black[i]) + (white[i + 1] - black[i + 1]) + (white[i + 2] - black[i + 2])) / 3.0;
            (truth[i], truth[i + 1], truth[i + 2]) = (black[i], black[i + 1], black[i + 2]);
            truth[i + 3] = (byte)Math.Clamp((int)Math.Round(255 - through), 0, 255);
        }

        // Holo pixels: where 6 % and 30 % differ in the screen truth is not known here; mark the ship view's
        // half-transparent pixels instead (truth alpha 3..250) as the "partial" set.
        var partial = new bool[w * h];
        var partialCount = 0;
        for (var p = 0; p < partial.Length; p++)
        {
            partial[p] = truth[(p * 4) + 3] is >= 3 and <= 250;
            partialCount += partial[p] ? 1 : 0;
        }

        // Other windows of the app over the overlay (the lock window): WGC captures one HWND, mask them out.
        var own = new bool[w * h];
        var ownCount = 0;
        foreach (Window other in Application.Current.Windows)
        {
            if (other == overlay || other == backdrop || !other.IsVisible)
            {
                continue;
            }

            var (ox, oy, ow, oh) = Bounds(other);
            Log($"  other window {other.GetType().Name} at ({ox - x},{oy - y}) {ow}×{oh}");
            for (var py = Math.Max(0, oy - y); py < Math.Min(h, oy - y + oh); py++)
            {
                for (var px = Math.Max(0, ox - x); px < Math.Min(w, ox - x + ow); px++)
                {
                    own[(py * w) + px] = true;
                }
            }
        }

        var rest = new bool[w * h];
        var partialRest = new bool[w * h];
        for (var p = 0; p < own.Length; p++)
        {
            ownCount += own[p] ? 1 : 0;
            rest[p] = !own[p];
            partialRest[p] = partial[p] && !own[p];
        }

        Log($"  partial pixels (truth alpha 3..250): {partialCount}, under other windows: {ownCount}");
        Compare("wgc vs screen truth, all without other windows", truth, wgc, rest);
        Compare("wgc vs screen truth, partial without other windows", truth, wgc, partialRest);
        Histogram("screen truth", truth);
        Histogram("wgc", wgc);
        Compare("wgc vs screen truth, all", truth, wgc);
        Compare("wgc vs screen truth, partial", truth, wgc, partial);
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
        {
            using var source = new WgcSource(Handle(overlay), cursor: false, secondary: true);
            using var frame = source.Wait(TimeSpan.FromSeconds(2));
            if (frame is not null)
            {
                var (sec, sw, sh) = source.Read(frame);
                Log($"  wgc IncludeSecondaryWindows reads {source.SecondaryWindows}, size {sw}×{sh}");
                if (sw == w && sh == h)
                {
                    Compare("wgc+secondary vs screen truth, all", truth, sec);
                    Compare("wgc+secondary vs screen truth, under other windows", truth, sec, own);
                    Png(sec, w, h, System.IO.Path.Combine(folder, string.Create(CultureInfo.InvariantCulture, $"g1-screen-wgc-secondary-{holo * 100:F0}.png")));
                }
            }
        }

        var pw = PrintWindowBgra(overlay);
        Compare("printWindow vs screen truth, all", truth, pw);
        Compare("printWindow vs screen truth, partial", truth, pw, partial);
        var tag = string.Create(CultureInfo.InvariantCulture, $"{holo * 100:F0}");
        foreach (var (name, bytes) in new[] { ("black", black), ("white", white), ("wgc", wgc), ("pw", pw), ("rtb", Rtb(overlay, w, h)) })
        {
            File.WriteAllBytes(System.IO.Path.Combine(folder, $"raw-{tag}-{name}-{w}x{h}.bgra"), bytes);
        }

        File.WriteAllBytes(System.IO.Path.Combine(folder, $"raw-{tag}-own-{w}x{h}.mask"), own.Select(b => (byte)(b ? 1 : 0)).ToArray());
        Png(truth, w, h, System.IO.Path.Combine(folder, $"g1-screen-truth-{tag}.png"));
        Png(wgc, w, h, System.IO.Path.Combine(folder, $"g1-screen-wgc-{tag}.png"));
        var worst = Enumerable.Range(0, w * h).Select(p => (p, d: Distance(truth, wgc, p * 4))).OrderByDescending(t => t.d).Take(5);
        foreach (var (p, d) in worst)
        {
            var i = p * 4;
            Log($"  worst ({p % w},{p / w}) d={d}: truth {truth[i + 2]:X2}{truth[i + 1]:X2}{truth[i]:X2} A{truth[i + 3]:X2}, wgc {wgc[i + 2]:X2}{wgc[i + 1]:X2}{wgc[i]:X2} A{wgc[i + 3]:X2}");
        }
    }

    private static async Task G1Overlay(Window overlay, SettingsSession session, string folder)
    {
        Cursor(5, 5);
        var original = session.Current.HoloOpacity;
        Log(string.Create(CultureInfo.InvariantCulture, $"G1 overlay: holo {original}"));

        session.ChangeHoloOpacity(0.06);
        await Delay(1500);
        var (_, _, w, h) = Bounds(overlay);
        var rtb6 = Rtb(overlay, w, h);
        var pw6 = PrintWindowBgra(overlay);
        var (wgc6, ww, wh) = Wgc(overlay);
        session.ChangeHoloOpacity(0.30);
        await Delay(1500);
        var rtb30 = Rtb(overlay, w, h);
        var (wgc30, _, _) = Wgc(overlay);
        session.ChangeHoloOpacity(original);
        Log(string.Create(CultureInfo.InvariantCulture, $"  bounds {w}×{h}, wgc {ww}×{wh}"));
        if (ww != w || wh != h)
        {
            Log("  size differs: no pixel comparison");
            return;
        }

        var holo = new bool[w * h];
        var holoCount = 0;
        for (var p = 0; p < holo.Length; p++)
        {
            holo[p] = Distance(rtb6, rtb30, p * 4) > 2;
            holoCount += holo[p] ? 1 : 0;
        }

        Log($"  holo pixels (rtb 6 % vs 30 % differ > 2): {holoCount}");
        Histogram("rtb 6 %", rtb6);
        Histogram("wgc 6 %", wgc6);
        Histogram("printWindow 6 %", pw6);
        Compare("6 % wgc vs rtb, all", rtb6, wgc6);
        Compare("6 % wgc vs rtb, holo", rtb6, wgc6, holo);
        Compare("30 % wgc vs rtb, all", rtb30, wgc30);
        Compare("30 % wgc vs rtb, holo", rtb30, wgc30, holo);
        Compare("6 % printWindow vs rtb, all", rtb6, pw6);
        Compare("6 % printWindow vs rtb, holo", rtb6, pw6, holo);
        AlphaForm("wgc 6 %", rtb6, wgc6);
        foreach (var (name, bytes) in new[] { ("rtb6", rtb6), ("wgc6", wgc6), ("pw6", pw6), ("rtb30", rtb30), ("wgc30", wgc30) })
        {
            Png(bytes, w, h, System.IO.Path.Combine(folder, $"g1-overlay-{name}.png"));
        }

        // The worst pixels, for the finding.
        var worst = Enumerable.Range(0, w * h).Select(p => (p, d: Distance(rtb6, wgc6, p * 4))).OrderByDescending(t => t.d).Take(8);
        foreach (var (p, d) in worst)
        {
            var i = p * 4;
            Log($"  worst ({p % w},{p / w}) d={d}: rtb {rtb6[i + 2]:X2}{rtb6[i + 1]:X2}{rtb6[i]:X2} A{rtb6[i + 3]:X2}, wgc {wgc6[i + 2]:X2}{wgc6[i + 1]:X2}{wgc6[i]:X2} A{wgc6[i + 3]:X2}");
        }
    }

    // ---- G4 ------------------------------------------------------------------------------------------------------

    private static int Changed(byte[] a, byte[] b, int width, int cx, int cy, int box)
    {
        var height = a.Length / 4 / width;
        var n = 0;
        for (var y = Math.Max(0, cy - box); y < Math.Min(height, cy + box); y++)
        {
            for (var x = Math.Max(0, cx - box); x < Math.Min(width, cx + box); x++)
            {
                n += Distance(a, b, ((y * width) + x) * 4) > 2 ? 1 : 0;
            }
        }

        return n;
    }

    private static async Task G4(Window overlay)
    {
        var (bx, by, w, h) = Bounds(overlay);
        var (cx, cy) = (w - 40, h - 40);
        foreach (var cursorOn in new[] { true, false })
        {
            Cursor(5, 5);
            await Delay(500);
            using var source = new WgcSource(Handle(overlay), cursorOn);
            using (var first = source.Wait(TimeSpan.FromSeconds(2)))
            {
                var before = first is null ? null : source.Read(first).Bgra;
                var arrived = source.Arrived;
                Cursor(bx + cx, by + cy);
                await Delay(600);
                var moved = source.Arrived - arrived;
                using var second = source.TryTake();
                var after = second is null ? before : source.Read(second).Bgra;
                var changed = before is null || after is null ? -1 : Changed(before, after, w, cx, cy, 48);
                Log($"G4 cursor capture {(cursorOn ? "on" : "off")}: frames after the move {moved}, pixels changed in 96×96 around the cursor {changed}");
            }

            // Moving over the window: frames per second.
            var start = source.Arrived;
            for (var i = 0; i < 30; i++)
            {
                Cursor(bx + cx - (i % 10 * 3), by + cy - (i % 7 * 3));
                await Delay(33);
            }

            Log($"G4 cursor capture {(cursorOn ? "on" : "off")}: 30 moves in ≈ 1 s over the window → {source.Arrived - start} frames");
        }

        Cursor(5, 5);
        await Delay(500);
        using (var source = new WgcSource(Handle(overlay), cursor: false))
        {
            using var first = source.Wait(TimeSpan.FromSeconds(2));
            var before = first is null ? null : source.Read(first).Bgra;
            var arrived = source.Arrived;
            var hr = NativeMethods.SetCloak(Handle(overlay), true);
            await Delay(1000);
            var during = source.Arrived - arrived;
            using var cloakedFrame = source.TryTake();
            string content = "no new frame";
            if (cloakedFrame is not null)
            {
                var bytes = source.Read(cloakedFrame).Bgra;
                long alpha = 0;
                for (var i = 3; i < bytes.Length; i += 4)
                {
                    alpha += bytes[i];
                }

                content = before is null ? "?" : string.Create(CultureInfo.InvariantCulture, $"Σalpha {alpha}, same as before: {bytes.AsSpan().SequenceEqual(before)}");
            }

            Log($"G4 cloak (hr {hr}): frames during 1 s cloaked {during}, last frame: {content}");
            arrived = source.Arrived;
            NativeMethods.SetCloak(Handle(overlay), false);
            await Delay(1000);
            using var back = source.TryTake();
            var same = back is not null && before is not null && source.Read(back).Bgra.AsSpan().SequenceEqual(before);
            Log($"G4 uncloak: frames in 1 s {source.Arrived - arrived}, picture same as before the cloak: {same}");
        }
    }

    // ---- G5 ------------------------------------------------------------------------------------------------------

    private static unsafe int YellowRing(Window overlay, string folder, string name)
    {
        var (x, y, w, h) = Bounds(overlay);
        const int Pad = 8;
        var (rx, ry, rw, rh) = (x - Pad, y - Pad, w + (2 * Pad), h + (2 * Pad));
        using var physical = NativeMethods.PhysicalPixelsScope.Enter();
        var section = NativeMethods.CreateTopDownDib(rw, rh, out var bits);
        var screen = NativeMethods.GetDC(0);
        var dc = NativeMethods.CreateCompatibleDC(screen);
        var old = NativeMethods.SelectObject(dc, section);
        const uint SRCCOPY = 0x00CC0020;
        const uint CAPTUREBLT = 0x40000000;
        NativeMethods.BitBlt(dc, 0, 0, rw, rh, screen, rx, ry, SRCCOPY | CAPTUREBLT);
        NativeMethods.GdiFlush();
        var bytes = new Span<byte>((void*)bits, rw * rh * 4).ToArray();
        NativeMethods.SelectObject(dc, old);
        NativeMethods.DeleteDC(dc);
        NativeMethods.ReleaseDC(0, screen);
        NativeMethods.DeleteObject(section);
        var yellow = 0;
        for (var py = 0; py < rh; py++)
        {
            for (var px = 0; px < rw; px++)
            {
                // The ring only: outside the window or within 3 px of its edge.
                var inside = px >= Pad + 3 && px < rw - Pad - 3 && py >= Pad + 3 && py < rh - Pad - 3;
                if (inside)
                {
                    continue;
                }

                var i = ((py * rw) + px) * 4;
                if (bytes[i + 2] > 180 && bytes[i + 1] > 130 && bytes[i] < 90)
                {
                    yellow++;
                }
            }
        }

        for (var i = 3; i < bytes.Length; i += 4)
        {
            bytes[i] = 255;
        }

        Png(bytes, rw, rh, System.IO.Path.Combine(folder, $"g5-{name}.png"));
        return yellow;
    }

    private static async Task G5(Window overlay, string folder)
    {
        Cursor(5, 5);
        Log($"G5 GraphicsCaptureSession.IsSupported: {GraphicsCaptureSession.IsSupported()}");
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 20348))
        {
            try
            {
                var status = await GraphicsCaptureAccess.RequestAccessAsync(GraphicsCaptureAccessKind.Borderless);
                Log($"G5 RequestAccessAsync(Borderless): {status}");
                var programmatic = await GraphicsCaptureAccess.RequestAccessAsync(GraphicsCaptureAccessKind.Programmatic);
                Log($"G5 RequestAccessAsync(Programmatic): {programmatic}");
            }
            catch (Exception error)
            {
                Log($"G5 RequestAccessAsync threw {error.GetType().Name}: {error.Message}");
            }
        }

        Log($"G5 yellow ring pixels without capture: {YellowRing(overlay, folder, "none")}");
        foreach (bool? border in new bool?[] { null, true, false })
        {
            using var source = new WgcSource(Handle(overlay), cursor: false, border);
            await Delay(1200);
            Log($"G5 border set {(border?.ToString() ?? "untouched")}: IsBorderRequired reads {source.BorderRequired}, yellow ring pixels {YellowRing(overlay, folder, $"border-{border?.ToString() ?? "default"}")}, frames {source.Arrived}");
        }
    }

    // ---- G6 ------------------------------------------------------------------------------------------------------

    private static async Task G6(Window overlay)
    {
        var (bx, by, w, h) = Bounds(overlay);
        var renders = 0;
        var signal = new RenderSignal(overlay.Dispatcher, () => renders++);
        signal.Attach();
        try
        {
            using (var source = new WgcSource(Handle(overlay), cursor: true))
            {
                using (source.Wait(TimeSpan.FromSeconds(2)))
                {
                }

                foreach (var phase in new[] { "away", "resting", "moving" })
                {
                    var (start, r0) = (source.Arrived, renders);
                    var until = DateTime.UtcNow.AddSeconds(60);
                    var i = 0;
                    switch (phase)
                    {
                        case "away":
                            Cursor(5, 5);
                            break;
                        case "resting":
                            Cursor(bx + w - 40, by + h - 40);
                            break;
                    }

                    await Delay(200);
                    (start, r0) = (source.Arrived, renders);
                    while (DateTime.UtcNow < until)
                    {
                        if (phase == "moving")
                        {
                            Cursor(bx + w - 40 - (i % 20 * 2), by + h - 40 - (i % 13 * 2));
                            i++;
                            await Delay(33);
                        }
                        else
                        {
                            await Delay(250);
                        }

                        // Frames are taken as a consumer would, so the pool never runs full.
                        using (source.TryTake())
                        {
                        }
                    }

                    Log($"G6 {phase} 60 s: FrameArrived {source.Arrived - start}, WPF render operations {renders - r0}");
                }
            }

            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100))
            {
                using var limited = new WgcSource(Handle(overlay), cursor: true, minInterval: TimeSpan.FromMilliseconds(100));
                using (limited.Wait(TimeSpan.FromSeconds(2)))
                {
                }

                var start = limited.Arrived;
                var until = DateTime.UtcNow.AddSeconds(20);
                var i = 0;
                while (DateTime.UtcNow < until)
                {
                    Cursor(bx + w - 40 - (i % 20 * 2), by + h - 40 - (i % 13 * 2));
                    i++;
                    await Delay(16);
                    using (limited.TryTake())
                    {
                    }
                }

                Log(string.Create(CultureInfo.InvariantCulture, $"G6 MinUpdateInterval reads {limited.MinUpdateInterval?.TotalMilliseconds} ms, moving 20 s at 60 Hz: FrameArrived {limited.Arrived - start}"));
            }
        }
        finally
        {
            signal.Detach();
            Cursor(5, 5);
        }
    }

}
