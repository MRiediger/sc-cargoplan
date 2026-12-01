using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using CargoPlan.App.Vr;
using CargoPlan.App.Win32;

namespace CargoPlan.App.Tests;

// T14.7a, D131: Windows.Graphics.Capture on a shown layered window like the overlay, with a D3D11 device of its own.
// Successors of the PrintWindow path's tests: the key, the red/blue swap and the corner mask (FramePixelsTests) became the
// window's own alpha in BGRA (S14.7 G1); the dirty signal (RenderSignalTests) became WGC's frames, which come only on a
// change (G6); the scan's pause (VrScanPauseTests) became "a cloaked window delivers nothing" (G4).
public class WgcSourceTests
{
    private static readonly TimeSpan Settle = TimeSpan.FromMilliseconds(400);
    private static readonly TimeSpan Rest = TimeSpan.FromMilliseconds(600);

    [Fact]
    public void A_frame_carries_the_windows_alpha_premultiplied_in_bgra() => Sta.Run(() =>
    {
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);

        var size = NextFrame(source);
        var texture = source.Commit();
        var picture = TextureReader.Read(source, texture);

        D3D11.Desc(texture).Format.Should().Be(D3D11.FormatB8G8R8A8Unorm, "SteamVR reads the format from the texture: no swap");
        (picture.Width, picture.Height).Should().Be((size.Width, size.Height));
        picture.Near(scene.Pixel(100, 30), 0x80, 0x80, 0x80, 0x80).Should().BeTrue($"50 % white is premultiplied, got {picture.At(scene.Pixel(100, 30))}");
        picture.Near(scene.Pixel(30, 30), 0x00, 0x00, 0xFF, 0xFF).Should().BeTrue($"opaque red stays opaque, got {picture.At(scene.Pixel(30, 30))}");
        picture.Near(scene.Pixel(140, 30), 0, 0, 0, 0).Should().BeTrue($"nothing drawn is clear, got {picture.At(scene.Pixel(140, 30))}");
        picture.Near(scene.Pixel(1, 1), 0, 0, 0, 0).Should().BeTrue($"outside the root border's rounding is clear, got {picture.At(scene.Pixel(1, 1))}");
    });

    [Fact]
    public void At_rest_no_frame_arrives() => Sta.Run(() =>
    {
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);
        NextFrame(source);
        Quiet(source);

        var arrived = source.Arrived;
        Pump(Rest);

        source.Poll().Should().BeNull();
        source.Arrived.Should().Be(arrived);
    });

    [Fact]
    public void A_colour_change_of_a_brush_delivers_a_frame() => Sta.Run(() =>
    {
        // A Freezable changes without a layout pass.
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);
        NextFrame(source);
        Quiet(source);

        scene.Brush.Color = Colors.Orange;

        NextFrame(source);
    });

    [Fact]
    public void A_camera_move_in_a_viewport_delivers_a_frame() => Sta.Run(() =>
    {
        // The holo turns by its camera alone (D83).
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);
        NextFrame(source);
        Quiet(source);

        scene.Camera.Position = new Point3D(0.5, 1, 4);

        NextFrame(source);
    });

    [Fact]
    public void A_cloaked_window_shows_no_blank_picture() => Sta.Run(() =>
    {
        // The scan cloaks our windows over the contract (D100), which PrintWindow turned into an empty picture, so the feed
        // paused (VrScanPause). WGC: the cloak alone delivers nothing; a change while cloaked delivers the window as it is
        // drawn, never a blank one (T14.7a, finer than S14.7 G4's "0 frames in 1 s", which saw no change).
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);
        NextFrame(source);
        Quiet(source);
        var arrived = source.Arrived;

        NativeMethods.SetCloak(scene.Handle, true).Should().Be(0);
        try
        {
            Pump(Rest);
            source.Arrived.Should().Be(arrived, "the cloak alone is no change");
            source.Poll().Should().BeNull();

            scene.Brush.Color = Colors.Orange;
            NextFrame(source);
            var picture = TextureReader.Read(source, source.Commit());

            picture.Near(scene.Pixel(30, 30), 0x00, 0x00, 0xFF, 0xFF).Should().BeTrue($"the window, not a blank, got {picture.At(scene.Pixel(30, 30))}");
            picture.Near(scene.Pixel(130, 50), 0x00, 0xA5, 0xFF, 0xFF).Should().BeTrue($"with the change, got {picture.At(scene.Pixel(130, 50))}");
        }
        finally
        {
            NativeMethods.SetCloak(scene.Handle, false);
        }
    });

    [Fact]
    public void A_new_size_delivers_a_frame_of_that_size_and_a_texture_to_match() => Sta.Run(() =>
    {
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle, cursor: false);
        var before = NextFrame(source);
        source.Drop();

        scene.Window.Width += 40;

        // The first frame of the new size may still come in a surface of the old one (cut to it); the pool is made anew,
        // and the frames after it fill the texture.
        var until = DateTime.UtcNow + TimeSpan.FromSeconds(3);
        var widths = new List<string>();
        while (true)
        {
            var after = NextFrame(source, size => size.Width > before.Width);
            var desc = D3D11.Desc(source.Commit());
            widths.Add($"{after.Width}->{desc.Width}");
            if (desc.Width == (uint)after.Width && desc.Height == (uint)after.Height)
            {
                break;
            }

            DateTime.UtcNow.Should().BeBefore(until, $"a texture of the new size should follow ({string.Join(", ", widths)})");
        }
    });

    [Fact]
    public void After_dispose_nothing_arrives() => Sta.Run(() =>
    {
        // Successor of "Detached_it_signals_nothing" (T14.2).
        using var scene = new Scene();
        var source = new WgcSource(scene.Handle, cursor: false);
        NextFrame(source);
        Quiet(source);
        var arrived = source.Arrived;

        source.Dispose();
        scene.Brush.Color = Colors.Orange;
        Pump(Rest);

        source.Arrived.Should().Be(arrived);
    });

    [Fact]
    public void The_overlays_capture_shows_the_cursor_and_no_border() => Sta.Run(() =>
    {
        // Successor of the cursor drawn into the picture (T14.2, K3); the yellow border is off from build 20348 (S14.7 G5).
        using var scene = new Scene();
        using var source = new WgcSource(scene.Handle);

        source.IsCursorCaptureEnabled.Should().BeTrue();
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 20348))
        {
            source.IsBorderRequired.Should().BeFalse();
        }
    });

    /// <summary>Pumps the window's dispatcher until a frame waits that matches, or fails after 3 s.</summary>
    private static VrFrameSize NextFrame(WgcSource source, Func<VrFrameSize, bool>? matches = null)
    {
        var until = DateTime.UtcNow + TimeSpan.FromSeconds(3);
        while (DateTime.UtcNow < until)
        {
            Pump(TimeSpan.FromMilliseconds(20));
            if (source.Poll() is { } size && (matches is null || matches(size)))
            {
                return size;
            }
        }

        throw new TimeoutException("no frame within 3 s");
    }

    /// <summary>Lets the start's frames come and drops them: from here on a frame means a change.</summary>
    private static void Quiet(WgcSource source)
    {
        Pump(Settle);
        source.Poll();
        source.Drop();
    }

    private static void Pump(TimeSpan duration)
    {
        // Background priority like the app's timers.
        DispatcherFrame frame = new();
        DispatcherTimer timer = new() { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    /// <summary>
    /// A shown layered window like the overlay, 220 × 60 DIP: a red border rounded by 16 at (0, 0), 60 × 60; 50 % white at
    /// (80, 10), 40 × 40; nothing at (140, 30); a small viewport at (160, 0).
    /// </summary>
    private sealed class Scene : IDisposable
    {
        public Scene()
        {
            Camera = new PerspectiveCamera(new Point3D(0, 0, 5), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), 40);
            var triangle = new GeometryModel3D(new MeshGeometry3D
            {
                Positions = [new(-1, -1, 0), new(1, -1, 0), new(0, 1, 0)],
                TriangleIndices = [0, 1, 2],
            }, new DiffuseMaterial(Brushes.White));
            var viewport = new Viewport3D { Camera = Camera, Width = 60, Height = 60 };
            viewport.Children.Add(new ModelVisual3D { Content = new Model3DGroup { Children = [triangle, new AmbientLight(Colors.White)] } });

            var canvas = new Canvas { Width = 220, Height = 60 };
            Add(canvas, new Border { Width = 60, Height = 60, CornerRadius = new CornerRadius(16), Background = Brushes.Red }, 0, 0);
            Add(canvas, new Rectangle { Width = 40, Height = 40, Fill = new SolidColorBrush(Color.FromArgb(0x80, 0xFF, 0xFF, 0xFF)) }, 80, 10);
            Add(canvas, new Rectangle { Width = 10, Height = 10, Fill = Brush }, 125, 45);
            Add(canvas, viewport, 160, 0);

            Window = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                ShowActivated = false,
                ShowInTaskbar = false,
                Width = 220,
                Height = 60,
                Left = 100,
                Top = 100,
                Content = canvas,
            };
            Window.Show();
            Handle = new WindowInteropHelper(Window).Handle;
            Pump(Settle);
        }

        public Window Window { get; }

        public nint Handle { get; }

        public SolidColorBrush Brush { get; } = new(Colors.SteelBlue);

        public PerspectiveCamera Camera { get; }

        /// <summary>A point in DIP as a pixel of the frame.</summary>
        public (int X, int Y) Pixel(double x, double y)
        {
            var dpi = VisualTreeHelper.GetDpi(Window);
            return ((int)Math.Round(x * dpi.DpiScaleX), (int)Math.Round(y * dpi.DpiScaleY));
        }

        public void Dispose() => Window.Close();

        private static void Add(Canvas canvas, UIElement element, double left, double top)
        {
            Canvas.SetLeft(element, left);
            Canvas.SetTop(element, top);
            canvas.Children.Add(element);
        }
    }
}

/// <summary>Our texture read back through a staging copy (tests only): BGRA, top-down, tightly packed.</summary>
internal sealed unsafe record TexturePicture(int Width, int Height, byte[] Bgra)
{
    public string At((int X, int Y) p)
    {
        var i = ((p.Y * Width) + p.X) * 4;
        return $"B{Bgra[i]:X2} G{Bgra[i + 1]:X2} R{Bgra[i + 2]:X2} A{Bgra[i + 3]:X2}";
    }

    /// <summary>Each channel within ±1, as in S14.7 G1.</summary>
    public bool Near((int X, int Y) p, byte b, byte g, byte r, byte a)
    {
        var i = ((p.Y * Width) + p.X) * 4;
        return Math.Abs(Bgra[i] - b) <= 1 && Math.Abs(Bgra[i + 1] - g) <= 1 && Math.Abs(Bgra[i + 2] - r) <= 1 && Math.Abs(Bgra[i + 3] - a) <= 1;
    }
}

internal static unsafe class TextureReader
{
    // ID3D11DeviceContext slots, d3d11.h of Windows Kits 10.0.26100.0 (ID3D11DeviceContextVtbl).
    private const int ContextMap = 14;
    private const int ContextUnmap = 15;
    private const int ContextCopyResource = 47;
    private const uint UsageStaging = 3;
    private const uint CpuAccessRead = 0x20000;
    private const uint MapRead = 1;

    [StructLayout(LayoutKind.Sequential)]
    private struct MappedSubresource
    {
        public nint Data;
        public uint RowPitch;
        public uint DepthPitch;
    }

    public static TexturePicture Read(WgcSource source, nint texture)
    {
        var desc = D3D11.Desc(texture);
        var staging = D3D11.CreateTexture(source.Device, desc with { Usage = UsageStaging, BindFlags = 0, CpuAccessFlags = CpuAccessRead, MiscFlags = 0 });
        try
        {
            var context = source.Context;
            ((delegate* unmanaged[Stdcall]<nint, nint, nint, void>)D3D11.Slot(context, ContextCopyResource))(context, staging, texture);
            MappedSubresource mapped;
            Marshal.ThrowExceptionForHR(((delegate* unmanaged[Stdcall]<nint, nint, uint, uint, uint, MappedSubresource*, int>)D3D11.Slot(context, ContextMap))(context, staging, 0, MapRead, 0, &mapped));
            try
            {
                var (width, height) = ((int)desc.Width, (int)desc.Height);
                var bytes = new byte[width * height * 4];
                for (var row = 0; row < height; row++)
                {
                    new ReadOnlySpan<byte>((byte*)mapped.Data + (row * mapped.RowPitch), width * 4).CopyTo(bytes.AsSpan(row * width * 4));
                }

                return new TexturePicture(width, height, bytes);
            }
            finally
            {
                ((delegate* unmanaged[Stdcall]<nint, nint, uint, void>)D3D11.Slot(context, ContextUnmap))(context, staging, 0);
            }
        }
        finally
        {
            Marshal.Release(staging);
        }
    }
}
