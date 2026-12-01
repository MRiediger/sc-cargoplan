using Valve.VR;

namespace CargoPlan.App.Vr;

/// <summary>
/// The one overlay (D131, T14.7a): a D3D11 texture through SetOverlayTexture doesn't flicker on a change (S14.7 G2), so the
/// double buffer of T14.2 is gone. Premultiplied, because WGC gives the window's alpha premultiplied (G1); shown with the
/// first texture SteamVR takes, so the headset never shows an empty quad. VR thread only.
/// </summary>
internal sealed class VrOverlayHost(IOpenVr vr)
{
    public const string Key = "cargoplan.vr";
    public const string Name = "SC-CargoPlan";

    private ulong _handle;
    private bool _shown;

    /// <summary>Creates the overlay; on a refusal returns it (KeyInUse: a second instance).</summary>
    public EVROverlayError Create()
    {
        var error = vr.CreateOverlay(Key, Name, out _handle);
        if (error != EVROverlayError.None)
        {
            _handle = 0;
            return error;
        }

        Check("SetOverlayFlag(IsPremultiplied)", vr.SetFlag(_handle, VROverlayFlags.IsPremultiplied, true));
        return error;
    }

    public void Apply(VrOffset offset, HmdMatrix34_t transform)
    {
        Check("SetOverlayWidthInMeters", vr.SetWidth(_handle, (float)offset.WidthMeters));
        Check("SetOverlayAlpha", vr.SetAlpha(_handle, (float)offset.Opacity));
        Check("SetOverlayTransformAbsolute", vr.SetTransform(_handle, transform));
    }

    /// <summary>The transform alone, for the place mode's every poll (T14.3b): width and alpha stay as applied.</summary>
    public void Move(HmdMatrix34_t transform) => Check("SetOverlayTransformAbsolute", vr.SetTransform(_handle, transform));

    /// <summary>Hands our texture (an ID3D11Texture2D*) to the overlay and shows it the first time SteamVR takes one.</summary>
    public EVROverlayError Upload(nint texture)
    {
        var error = vr.SetTexture(_handle, texture);
        Check("SetOverlayTexture", error);
        if (error == EVROverlayError.None && !_shown)
        {
            Check("ShowOverlay", vr.Show(_handle));
            _shown = true;
        }

        return error;
    }

    /// <summary>Drains the overlay's queue, so nothing piles up; no event of it is needed since the double buffer is gone.</summary>
    public void Poll()
    {
        while (vr.PollOverlay(_handle) is not null)
        {
        }
    }

    public void Destroy()
    {
        if (_handle != 0)
        {
            Check("DestroyOverlay", vr.DestroyOverlay(_handle));
        }

        (_handle, _shown) = (0, false);
    }

    private static void Check(string call, EVROverlayError error)
    {
        if (error != EVROverlayError.None)
        {
            AppLog.Write(OpenVrSession.LogContext, $"{call}: {error}");
        }
    }
}
