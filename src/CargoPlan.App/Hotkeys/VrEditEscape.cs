namespace CargoPlan.App.Hotkeys;

/// <summary>
/// Esc ends VR edit (K15, D132, gate 2): in VR it closes the mobiGlas like F1, but only a key of ours toggles VR edit,
/// so after Esc a key shared with the mobiGlas ran the wrong way round. Polled like a hotkey (D97: no hook, the key
/// reaches the game too), with <see cref="HotkeyPoller{TAction}"/>'s edges, but no setting: it only ends VR edit, never
/// starts it, and only with Star Citizen in front while VR edit is on. Plain Esc only, exact modifiers as every hotkey.
/// </summary>
/// <param name="isKeyDown">Whether the virtual key is down now; GetAsyncKeyState in the app, a set of keys in tests.</param>
public sealed class VrEditEscape(Func<uint, bool> isKeyDown)
{
    // Source: https://learn.microsoft.com/en-us/windows/win32/inputdev/virtual-key-codes
    private const uint VK_ESCAPE = 0x1B;

    private readonly HotkeyPoller<VrEditKey> _poller = Create(isKeyDown);

    private enum VrEditKey
    {
        Escape,
    }

    /// <returns>true once per press of Esc that should end VR edit.</returns>
    /// <param name="foregroundProcessName">The foreground window's process; null for none or our own.</param>
    /// <param name="ownProcessInFront">One of our windows is in front: there Esc closes dialogs and ends a recording.</param>
    /// <param name="vrEditing">Off, nothing to end; a key held since then is no press when it goes on.</param>
    public bool Poll(string? foregroundProcessName, bool ownProcessInFront, bool vrEditing)
    {
        var armed = vrEditing && !ownProcessInFront
            && string.Equals(foregroundProcessName, AutoLockRule.GameProcessName, StringComparison.OrdinalIgnoreCase);
        return _poller.PollEdges(armed).Pressed.Count > 0;
    }

    private static HotkeyPoller<VrEditKey> Create(Func<uint, bool> isKeyDown)
    {
        var poller = new HotkeyPoller<VrEditKey>(isKeyDown);
        poller.Set(VrEditKey.Escape, new Hotkey(HotkeyModifiers.None, VK_ESCAPE));
        return poller;
    }
}
