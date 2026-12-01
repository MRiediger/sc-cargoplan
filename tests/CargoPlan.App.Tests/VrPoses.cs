using Valve.VR;

namespace CargoPlan.App.Tests;

/// <summary>Head poses and matrix comparison for the VR placement and session tests (T14.3b).</summary>
internal static class VrPoses
{
    /// <summary>An HMD pose turned by an OpenVR yaw (left = positive) about +Y, at a position.</summary>
    public static HmdMatrix34_t Pose(double openVrYawDegrees, (float X, float Y, float Z) at = default) =>
        Pose(openVrYawDegrees, 0, at);

    /// <summary>An HMD pose turned by an OpenVR yaw about +Y, then pitched about its own X (positive = looking up).</summary>
    public static HmdMatrix34_t Pose(double openVrYawDegrees, double pitch, (float X, float Y, float Z) at = default)
    {
        var (sy, cy) = Math.SinCos(openVrYawDegrees * Math.PI / 180);
        var (sp, cp) = Math.SinCos(pitch * Math.PI / 180);

        // Ry · Rx, as VrPlacement builds the overlay's rotation.
        return new HmdMatrix34_t
        {
            m0 = (float)cy,
            m1 = (float)(sy * sp),
            m2 = (float)(sy * cp),
            m3 = at.X,
            m4 = 0,
            m5 = (float)cp,
            m6 = (float)-sp,
            m7 = at.Y,
            m8 = (float)-sy,
            m9 = (float)(cy * sp),
            m10 = (float)(cy * cp),
            m11 = at.Z,
        };
    }

    public static float[] Elements(HmdMatrix34_t t) =>
        [t.m0, t.m1, t.m2, t.m3, t.m4, t.m5, t.m6, t.m7, t.m8, t.m9, t.m10, t.m11];

    /// <summary>Every element within <paramref name="precision"/>; the transforms go through float.</summary>
    public static bool Near(HmdMatrix34_t actual, HmdMatrix34_t expected, double precision = 1e-4) =>
        Elements(actual).Zip(Elements(expected)).All(p => Math.Abs(p.First - p.Second) <= precision);
}
