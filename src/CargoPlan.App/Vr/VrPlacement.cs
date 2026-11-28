using CargoPlan.App.Settings;
using Valve.VR;

namespace CargoPlan.App.Vr;

/// <summary>
/// Where the overlay hangs relative to the head at the recenter (D131): the yaw is the user's, <b>positive = right of the
/// view</b>, the pitch <b>positive = above</b> eye height; distance, height and width in metres, opacity 0–1. Filled from
/// settings.json's <c>vr</c> (T14.3a), changed by the place mode's release (T14.3b).
/// </summary>
internal sealed record VrOffset(double YawDegrees, double PitchDegrees, double DistanceMeters, double HeightMeters, double WidthMeters, double Opacity)
{
    /// <summary>The defaults of <see cref="VrSettings"/>: one source for both (T14.3a).</summary>
    public static VrOffset Default { get; } = From(VrSettings.Default);

    /// <summary>The placement values of the settings; on and off is the session's, not the offset's.</summary>
    public static VrOffset From(VrSettings vr) =>
        new(vr.YawDegrees, vr.PitchDegrees, vr.DistanceMeters, vr.HeightMeters, vr.WidthMeters, vr.Opacity);
}

/// <summary>A placement and the two yaws it came from, for the log (OpenVR sense: positive = left).</summary>
internal readonly record struct VrPlace(double HeadYawDegrees, double OverlayYawDegrees, HmdMatrix34_t Transform);

/// <summary>The place mode's result (T14.3b, K1): the new offset, and whether a range of the settings cut it.</summary>
internal readonly record struct VrReleased(VrOffset Offset, bool Clamped);

/// <summary>Head pose → overlay transform (D131), pure maths: testable without SteamVR.</summary>
internal static class VrPlacement
{
    /// <summary>A head at the origin looking down −Z: the placement when the headset's pose isn't valid.</summary>
    public static HmdMatrix34_t Identity => new() { m0 = 1, m5 = 1, m10 = 1 };

    /// <summary>
    /// The OpenVR yaw of a pose in degrees: 0 = looking down −Z, positive = turned left about +Y. The forward axis is the
    /// pose's −Z column; for R = Ry(θ) its third column is (sin θ, 0, cos θ), so θ = atan2(m2, m10) (S14.0 G4).
    /// </summary>
    public static double HeadYawDegrees(HmdMatrix34_t pose) => Math.Atan2(pose.m2, pose.m10) * 180 / Math.PI;

    /// <summary>
    /// The pitch of a pose in degrees, positive = looking up. For R = Ry(θ) · Rx(φ) the forward axis −Z has the height
    /// sin φ = −m6 (T14.3b). The head's roll counts for nothing.
    /// </summary>
    public static double HeadPitchDegrees(HmdMatrix34_t pose) => Math.Asin(Math.Clamp(-pose.m6, -1, 1)) * 180 / Math.PI;

    /// <summary>Placed from a pose: its yaw and its position (recenter, D131).</summary>
    public static VrPlace Place(HmdMatrix34_t head, VrOffset offset) =>
        Place(HeadYawDegrees(head), (head.m3, head.m7, head.m11), offset);

    /// <summary>
    /// <c>overlayYaw = referenceYaw − userYaw</c> (the user's yaw turns right, OpenVR's left);
    /// <c>R = Ry(overlayYaw) · Rx(pitch)</c>, <c>t = R · (0, 0, −distance) + (0, height, 0) + head position</c>: a positive
    /// pitch lifts the overlay on its arc and tilts it towards the head (E1 of T14.3a); at pitch 0 it is D131's formula.
    /// </summary>
    /// <param name="referenceYawDegrees">OpenVR sense: the head's yaw at the recenter.</param>
    public static VrPlace Place(double referenceYawDegrees, (double X, double Y, double Z) head, VrOffset offset)
    {
        var overlayYaw = referenceYawDegrees - offset.YawDegrees;
        var (sy, cy) = Math.SinCos(overlayYaw * Math.PI / 180);
        var (sp, cp) = Math.SinCos(offset.PitchDegrees * Math.PI / 180);
        var d = offset.DistanceMeters;

        // Ry = [[cy,0,sy],[0,1,0],[-sy,0,cy]], Rx = [[1,0,0],[0,cp,-sp],[0,sp,cp]]; R · (0, 0, −d) = −d · (third column).
        var transform = new HmdMatrix34_t
        {
            m0 = (float)cy,
            m1 = (float)(sy * sp),
            m2 = (float)(sy * cp),
            m3 = (float)((-d * sy * cp) + head.X),
            m4 = 0,
            m5 = (float)cp,
            m6 = (float)-sp,
            m7 = (float)((d * sp) + offset.HeightMeters + head.Y),
            m8 = (float)-sy,
            m9 = (float)(cy * sp),
            m10 = (float)(cy * cp),
            m11 = (float)((-d * cy * cp) + head.Z),
        };
        return new VrPlace(referenceYawDegrees, overlayYaw, transform);
    }

    /// <summary>
    /// The place mode while held (T14.3b, K1): head-locked, straight ahead of the head at the offset's distance, with its
    /// height, so the release doesn't move it. The stored yaw and pitch count for nothing until then.
    /// </summary>
    public static VrPlace Hold(HmdMatrix34_t head, VrOffset offset) =>
        Place(HeadYawDegrees(head), (head.m3, head.m7, head.m11), offset with { YawDegrees = 0, PitchDegrees = HeadPitchDegrees(head) });

    /// <summary>
    /// The place mode's release (T14.3b, K1): the yaw is the turn from the reference to the head of now, to the right
    /// (OpenVR: reference − head, the short way round), the pitch the head's; both within the ranges of the settings
    /// (T14.3a), the rest of the offset as it was. Placed from the reference with it, the overlay is where it was held.
    /// </summary>
    /// <param name="referenceYawDegrees">OpenVR sense: the head's yaw at the last recenter.</param>
    public static VrReleased Release(double referenceYawDegrees, HmdMatrix34_t head, VrOffset offset)
    {
        var yaw = Math.IEEERemainder(referenceYawDegrees - HeadYawDegrees(head), 360);
        var pitch = HeadPitchDegrees(head);
        var clampedYaw = Math.Clamp(yaw, -VrSettings.MaxYawDegrees, VrSettings.MaxYawDegrees);
        var clampedPitch = Math.Clamp(pitch, -VrSettings.MaxPitchDegrees, VrSettings.MaxPitchDegrees);
        return new VrReleased(
            offset with { YawDegrees = clampedYaw, PitchDegrees = clampedPitch },
            clampedYaw != yaw || clampedPitch != pitch);
    }
}
