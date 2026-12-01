using CargoPlan.App.Vr;
using Valve.VR;

namespace CargoPlan.App.Tests;

// T14.7a, D131: one overlay with a D3D11 texture (S14.7 G2: SetOverlayTexture doesn't flicker, so the double buffer of T14.2
// is gone). Premultiplied, because WGC gives the window's alpha premultiplied (G1); shown only once a texture has gone up.
public class VrOverlayHostTests
{
    private const ulong Overlay = 1;

    private readonly FakeOpenVr _vr = new();
    private readonly VrOverlayHost _host;

    public VrOverlayHostTests() => _host = new VrOverlayHost(_vr);

    [Fact]
    public void Create_makes_one_overlay_that_takes_premultiplied_alpha()
    {
        _host.Create().Should().Be(EVROverlayError.None);

        _vr.Calls.Should().Equal($"Create {VrOverlayHost.Key}", "Flag 1 IsPremultiplied True");
    }

    [Fact]
    public void A_refused_create_returns_the_error_and_sets_nothing()
    {
        _vr.CreateResults[VrOverlayHost.Key] = EVROverlayError.KeyInUse;

        _host.Create().Should().Be(EVROverlayError.KeyInUse);

        _vr.Calls.Should().Equal($"Create {VrOverlayHost.Key}");
    }

    [Fact]
    public void The_first_texture_shows_the_overlay_and_the_next_ones_only_go_up()
    {
        // Successor of the double buffer's "first frame shows after A has loaded" and "frames alternate" (T14.2).
        _host.Create();

        _host.Upload(101).Should().Be(EVROverlayError.None);
        _host.Upload(102).Should().Be(EVROverlayError.None);

        Shown().Should().Equal($"Texture {Overlay} 101", $"Show {Overlay}", $"Texture {Overlay} 102");
    }

    [Fact]
    public void A_refused_texture_shows_nothing_and_the_next_accepted_one_does()
    {
        // Successor of "A_failed_load_shows_nothing_and_takes_the_next_frame" (T14.2).
        _host.Create();
        _vr.TextureResult = EVROverlayError.InvalidTexture;

        _host.Upload(101).Should().Be(EVROverlayError.InvalidTexture);
        Shown().Should().Equal($"Texture {Overlay} 101");
        TestLog.Text().Should().Contain("SetOverlayTexture: InvalidTexture");

        _vr.TextureResult = EVROverlayError.None;
        _host.Upload(102);
        Shown().Should().Equal($"Texture {Overlay} 101", $"Texture {Overlay} 102", $"Show {Overlay}");
    }

    [Fact]
    public void Width_alpha_and_transform_go_to_the_one_overlay()
    {
        _host.Create();

        _host.Apply(VrOffset.Default, VrPlacement.Place(VrPlacement.Identity, VrOffset.Default).Transform);

        _vr.Calls.Skip(2).Should().Equal($"Width {Overlay} 0.6", $"Alpha {Overlay} 1", $"Transform {Overlay}");
    }

    [Fact]
    public void After_destroy_and_create_the_first_texture_shows_again()
    {
        // Successor of "Destroy_forgets_a_load_in_flight" (T14.2).
        _host.Create();
        _host.Upload(101);

        _host.Destroy();
        _host.Create();
        _host.Upload(102);

        Shown().Should().Equal($"Texture {Overlay} 101", $"Show {Overlay}", "Texture 2 102", "Show 2");
        _vr.Calls.Should().Contain($"Destroy {Overlay}");
    }

    private IReadOnlyList<string> Shown() =>
        [.. _vr.Calls.Where(c => c.StartsWith("Texture", StringComparison.Ordinal) || c.StartsWith("Show", StringComparison.Ordinal) || c.StartsWith("Hide", StringComparison.Ordinal))];
}
