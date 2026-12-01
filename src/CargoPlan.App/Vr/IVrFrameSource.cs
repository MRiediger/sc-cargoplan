namespace CargoPlan.App.Vr;

/// <summary>The size of a captured frame in physical pixels.</summary>
internal readonly record struct VrFrameSize(int Width, int Height);

/// <summary>
/// Where the VR feed's frames come from (T14.7a): <see cref="WgcSource"/> captures the window, the tests' fake hands out
/// sizes. Made, used and disposed on the VR thread only (D3D11's immediate context is not thread-safe). At most one frame
/// waits: <see cref="Poll"/> keeps the newest, so the capture's pool never fills up and drops the last frame of a change.
/// </summary>
internal interface IVrFrameSource : IDisposable
{
    /// <summary>Frames delivered since the start, for the log line; read on any thread.</summary>
    int Arrived { get; }

    /// <summary>One line for the log after the start (border, cursor, update interval).</summary>
    string Description { get; }

    /// <summary>Takes what arrived and keeps the newest frame, releasing older ones; its size, or null when none waits.</summary>
    VrFrameSize? Poll();

    /// <summary>Copies the waiting frame into the texture for SteamVR and releases the frame; returns that ID3D11Texture2D*, owned by the source.</summary>
    nint Commit();

    /// <summary>Releases the waiting frame unused (too large).</summary>
    void Drop();
}
