namespace CargoPlan.App.Vr;

/// <summary>
/// Whether this Windows can run the VR mode (T14.7a, decision of 1 Dec 2026 after S14.7): Windows 11 and up. The feed's
/// capture shows a yellow border around the mirrored window unless it is turned off, which works from build 20348 on
/// (<c>GraphicsCaptureSession.IsBorderRequired</c>, S14.7 G5); below Windows 11 the settings window explains it instead.
/// </summary>
internal static class VrSupport
{
    /// <summary>Windows 11's first build.</summary>
    public const int Windows11Build = 22000;

    public static bool IsAvailable => OperatingSystem.IsWindowsVersionAtLeast(10, 0, Windows11Build);
}
