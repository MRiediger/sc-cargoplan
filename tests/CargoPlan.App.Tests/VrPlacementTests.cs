using CargoPlan.App.Vr;
using Valve.VR;
using static CargoPlan.App.Tests.VrPoses;

namespace CargoPlan.App.Tests;

// D131: the user's yaw is positive = right of the view; OpenVR's +yaw turns left about +Y.
public class VrPlacementTests
{
    private const double Precision = 1e-4;

    [Fact]
    public void The_head_yaw_is_read_from_the_forward_axis_of_the_pose()
    {
        VrPlacement.HeadYawDegrees(Pose(12.7)).Should().BeApproximately(12.7, Precision);
        VrPlacement.HeadYawDegrees(Pose(-95)).Should().BeApproximately(-95, Precision);
    }

    [Fact]
    public void The_g4_log_example_gives_an_overlay_yaw_of_minus_17_3()
    {
        // S14.0 G4: headYaw(openvr)=12.7° userYaw=30.0° → overlayYaw(openvr)=-17.3°.
        var place = VrPlacement.Place(Pose(12.7), VrOffset.Default with { YawDegrees = 30 });

        place.HeadYawDegrees.Should().BeApproximately(12.7, Precision);
        place.OverlayYawDegrees.Should().BeApproximately(-17.3, Precision);
    }

    [Theory]
    [InlineData(30, 0.6)]
    [InlineData(-30, -0.6)]
    public void A_positive_user_yaw_puts_the_overlay_right_of_the_view(double userYaw, double x)
    {
        // Head at the origin looking down −Z: right is +X.
        var t = VrPlacement.Place(Pose(0), VrOffset.Default with { YawDegrees = userYaw, PitchDegrees = 0, DistanceMeters = 1.2, HeightMeters = 0 }).Transform;

        ((double)t.m3).Should().BeApproximately(x, Precision);
        ((double)t.m7).Should().BeApproximately(0, Precision);
        ((double)t.m11).Should().BeApproximately(-1.2 * Math.Cos(30 * Math.PI / 180), Precision);
    }

    [Fact]
    public void The_overlay_faces_back_along_its_own_yaw()
    {
        // Pitch 0: the overlay's own yaw is the overlay yaw, so it faces the head.
        var place = VrPlacement.Place(Pose(40), VrOffset.Default with { YawDegrees = 25, PitchDegrees = 0 });

        VrPlacement.HeadYawDegrees(place.Transform).Should().BeApproximately(place.OverlayYawDegrees, Precision);
        place.OverlayYawDegrees.Should().BeApproximately(15, Precision);
    }

    [Fact]
    public void Height_and_the_head_position_are_added()
    {
        var offset = VrOffset.Default with { YawDegrees = 0, PitchDegrees = 0, DistanceMeters = 1.2, HeightMeters = 0.1 };

        var t = VrPlacement.Place(Pose(0, (0.1f, 1.5f, -0.2f)), offset).Transform;

        ((double)t.m3).Should().BeApproximately(0.1, Precision);
        ((double)t.m7).Should().BeApproximately(1.6, Precision);
        ((double)t.m11).Should().BeApproximately(-1.4, Precision);
    }

    [Fact]
    public void The_rotation_is_yaw_times_pitch()
    {
        // R = Ry(overlayYaw) · Rx(pitch); yaw 0 leaves Rx alone.
        var pitch = 20 * Math.PI / 180;
        var t = VrPlacement.Place(Pose(0), VrOffset.Default with { YawDegrees = 0, PitchDegrees = 20 }).Transform;

        ((double)t.m5).Should().BeApproximately(Math.Cos(pitch), Precision);
        ((double)t.m6).Should().BeApproximately(-Math.Sin(pitch), Precision);
        ((double)t.m9).Should().BeApproximately(Math.Sin(pitch), Precision);
        ((double)t.m10).Should().BeApproximately(Math.Cos(pitch), Precision);
        ((double)t.m0).Should().BeApproximately(1, Precision);
    }

    [Fact]
    public void The_rotation_stays_orthonormal()
    {
        var t = VrPlacement.Place(Pose(73, (0.3f, 1.1f, 0.4f)), VrOffset.Default with { YawDegrees = -12, PitchDegrees = 35 }).Transform;
        double[][] rows = [[t.m0, t.m1, t.m2], [t.m4, t.m5, t.m6], [t.m8, t.m9, t.m10]];

        foreach (var row in rows)
        {
            row.Sum(v => v * v).Should().BeApproximately(1, Precision);
        }

        Dot(rows[0], rows[1]).Should().BeApproximately(0, Precision);
        Dot(rows[0], rows[2]).Should().BeApproximately(0, Precision);
        Dot(rows[1], rows[2]).Should().BeApproximately(0, Precision);
    }

    [Fact]
    public void The_defaults_are_the_values_of_the_game_gate()
    {
        // T14.5 (D131 addendum): 28 / 1 / 1.45 / 0.1 / 0.6 / 1.0; on and off is the session's, not the offset's.
        VrOffset.Default.Should().Be(new VrOffset(28, 1, 1.45, 0.1, 0.6, 1.0));
    }

    [Fact]
    public void The_offset_comes_from_the_vr_settings()
    {
        // T14.3a: one source for the defaults, settings.json's vr section.
        VrOffset.From(new Settings.VrSettings(true, -12.5, 10, 2, -0.3, 1.1, 0.8)).Should().Be(new VrOffset(-12.5, 10, 2, -0.3, 1.1, 0.8));
        VrOffset.Default.Should().Be(VrOffset.From(Settings.VrSettings.Default));
    }


    private static double Dot(double[] a, double[] b) => (a[0] * b[0]) + (a[1] * b[1]) + (a[2] * b[2]);

    // T14.3b (E1 of T14.3a): a positive pitch lifts the overlay on its arc above eye height and tilts it towards the head.

    [Fact]
    public void A_positive_pitch_lifts_the_overlay_on_its_arc_and_turns_it_to_the_head()
    {
        var head = (X: 0.2f, Y: 1.1f, Z: -0.3f);
        var t = VrPlacement.Place(Pose(0, at: head), VrOffset.Default with { YawDegrees = 0, PitchDegrees = 30, DistanceMeters = 2, HeightMeters = 0.1 }).Transform;

        ((double)t.m3).Should().BeApproximately(head.X, Precision);
        ((double)t.m7).Should().BeApproximately(head.Y + (2 * Math.Sin(30 * Math.PI / 180)) + 0.1, Precision);
        ((double)t.m11).Should().BeApproximately(head.Z - (2 * Math.Cos(30 * Math.PI / 180)), Precision);
        FacesTheHead(t, (head.X, head.Y + 0.1, head.Z));
    }

    [Fact]
    public void Yaw_and_pitch_together_still_face_the_head()
    {
        var t = VrPlacement.Place(Pose(40, at: (0.3f, 1.2f, 0.1f)), VrOffset.Default with { YawDegrees = -25, PitchDegrees = -35, HeightMeters = 0 }).Transform;

        FacesTheHead(t, (0.3, 1.2, 0.1));
    }

    [Fact]
    public void The_head_pitch_is_read_from_the_forward_axis_of_the_pose()
    {
        VrPlacement.HeadPitchDegrees(Pose(20, pitch: 15)).Should().BeApproximately(15, Precision);
        VrPlacement.HeadPitchDegrees(Pose(-70, pitch: -40)).Should().BeApproximately(-40, Precision);
        VrPlacement.HeadYawDegrees(Pose(-70, pitch: -40)).Should().BeApproximately(-70, Precision);
    }

    // T14.3b, K1: the place mode. Held: head-locked in front of the head; released: the offset from the pose.

    [Fact]
    public void Held_the_overlay_hangs_in_front_of_the_head_at_its_distance()
    {
        var head = Pose(35, pitch: -20, at: (0.1f, 1.0f, 0.2f));
        var t = VrPlacement.Hold(head, VrOffset.Default with { YawDegrees = 30, PitchDegrees = 10, DistanceMeters = 1.5, HeightMeters = 0 }).Transform;

        // Straight ahead along the head's forward axis (−Z column), whatever the stored yaw and pitch.
        ((double)t.m3).Should().BeApproximately(0.1 - (1.5 * head.m2), Precision);
        ((double)t.m7).Should().BeApproximately(1.0 - (1.5 * head.m6), Precision);
        ((double)t.m11).Should().BeApproximately(0.2 - (1.5 * head.m10), Precision);
        FacesTheHead(t, (0.1, 1.0, 0.2));
    }

    [Fact]
    public void Released_the_yaw_is_the_turn_from_the_reference_to_the_right_and_the_pitch_that_of_the_head()
    {
        // Reference 10° (OpenVR, left), head now at −30°: turned 40° to the right, looking 12° down.
        var released = VrPlacement.Release(10, Pose(-30, pitch: -12), VrOffset.Default);

        released.Offset.YawDegrees.Should().BeApproximately(40, Precision);
        released.Offset.PitchDegrees.Should().BeApproximately(-12, Precision);
        released.Clamped.Should().BeFalse();
    }

    [Fact]
    public void Released_the_overlay_stays_where_it_was_held()
    {
        var head = Pose(-30, pitch: -12, at: (0.1f, 1.2f, 0f));
        var offset = VrOffset.Default with { DistanceMeters = 1.4, HeightMeters = 0.05 };
        var held = VrPlacement.Hold(head, offset).Transform;

        var released = VrPlacement.Release(10, head, offset);
        var placed = VrPlacement.Place(10, (0.1, 1.2, 0), released.Offset).Transform;

        Same(placed, held);
    }

    [Fact]
    public void A_recenter_after_the_release_restores_the_same_place_relative_to_the_head()
    {
        var offset = VrOffset.Default;
        var released = VrPlacement.Release(10, Pose(-30, pitch: -12), offset).Offset;

        // Recentered later with the head 70° to the left: the overlay is where it was, relative to the reference.
        var then = VrPlacement.Place(10, (0, 0, 0), released).Transform;
        var now = VrPlacement.Place(Pose(70), released).Transform;

        Same(now, Rotated(then, 60));
    }

    [Theory]
    [InlineData(170, -170, -20)]
    [InlineData(-170, 170, 20)]
    public void The_released_yaw_takes_the_short_way_round(double reference, double head, double expected)
    {
        VrPlacement.Release(reference, Pose(head), VrOffset.Default).Offset.YawDegrees.Should().BeApproximately(expected, Precision);
    }

    [Theory]
    [InlineData(-120, 0, 90, 0)]
    [InlineData(120, 0, -90, 0)]
    [InlineData(0, 75, 0, 60)]
    [InlineData(0, -80, 0, -60)]
    public void The_released_offset_is_clamped_to_the_ranges_of_the_settings(double head, double pitch, double yaw, double clampedPitch)
    {
        var released = VrPlacement.Release(0, Pose(head, pitch), VrOffset.Default);

        released.Offset.YawDegrees.Should().BeApproximately(yaw, Precision);
        released.Offset.PitchDegrees.Should().BeApproximately(clampedPitch, Precision);
        released.Clamped.Should().BeTrue();
    }

    [Fact]
    public void Releasing_keeps_distance_height_width_and_opacity()
    {
        var offset = new VrOffset(30, 0, 2.5, -0.4, 1.1, 0.7);

        var released = VrPlacement.Release(0, Pose(-10, pitch: 5), offset).Offset;

        (released.DistanceMeters, released.HeightMeters, released.WidthMeters, released.Opacity).Should().Be((2.5, -0.4, 1.1, 0.7));
    }

    /// <summary>The overlay's front (+Z of its rotation) points from its centre at <paramref name="head"/>.</summary>
    private static void FacesTheHead(HmdMatrix34_t t, (double X, double Y, double Z) head)
    {
        double[] toHead = [head.X - t.m3, head.Y - t.m7, head.Z - t.m11];
        var length = Math.Sqrt(Dot(toHead, toHead));
        double[] front = [t.m2, t.m6, t.m10];

        Dot(front, [.. toHead.Select(v => v / length)]).Should().BeApproximately(1, Precision);
    }

    private static void Same(HmdMatrix34_t actual, HmdMatrix34_t expected)
    {
        float[] a = [actual.m0, actual.m1, actual.m2, actual.m3, actual.m4, actual.m5, actual.m6, actual.m7, actual.m8, actual.m9, actual.m10, actual.m11];
        float[] e = [expected.m0, expected.m1, expected.m2, expected.m3, expected.m4, expected.m5, expected.m6, expected.m7, expected.m8, expected.m9, expected.m10, expected.m11];
        for (var i = 0; i < a.Length; i++)
        {
            ((double)a[i]).Should().BeApproximately(e[i], Precision, $"m{i}");
        }
    }

    /// <summary><paramref name="t"/> turned about +Y through the origin by an OpenVR yaw.</summary>
    private static HmdMatrix34_t Rotated(HmdMatrix34_t t, double openVrYawDegrees)
    {
        var (s, c) = Math.SinCos(openVrYawDegrees * Math.PI / 180);
        (double X, double Y, double Z) Turn(double x, double y, double z) => ((c * x) + (s * z), y, (-s * x) + (c * z));
        var (c0x, c0y, c0z) = Turn(t.m0, t.m4, t.m8);
        var (c1x, c1y, c1z) = Turn(t.m1, t.m5, t.m9);
        var (c2x, c2y, c2z) = Turn(t.m2, t.m6, t.m10);
        var (px, py, pz) = Turn(t.m3, t.m7, t.m11);
        return new HmdMatrix34_t
        {
            m0 = (float)c0x,
            m1 = (float)c1x,
            m2 = (float)c2x,
            m3 = (float)px,
            m4 = (float)c0y,
            m5 = (float)c1y,
            m6 = (float)c2y,
            m7 = (float)py,
            m8 = (float)c0z,
            m9 = (float)c1z,
            m10 = (float)c2z,
            m11 = (float)pz,
        };
    }
}
