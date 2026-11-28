namespace CargoPlan.App.Hotkeys;

/// <summary>When polled hotkeys may fire (D97); the polling itself is <see cref="HotkeyPoller{TAction}"/>.</summary>
public static class HotkeyPoller
{
    /// <summary>
    /// Star Citizen or one of our windows in front, not recording, no text box of ours with the focus. Another program in
    /// front never: a polled key can't be taken from it, so "Ctrl+Alt+L" in Excel would switch the lock too.
    /// </summary>
    /// <param name="textInputFocused">Counts only with our own window in front: WPF may still name the editor cell after
    /// the switch to the game, where nobody types into it (K2).</param>
    public static bool IsArmed(bool suspended, bool textInputFocused, bool ownProcessInFront, string? foregroundProcessName) =>
        !suspended && (ownProcessInFront
            ? !textInputFocused
            : string.Equals(foregroundProcessName, AutoLockRule.GameProcessName, StringComparison.OrdinalIgnoreCase));
}

/// <summary>What one poll found: the presses that fire and the releases of hotkeys that report them (T14.3b).</summary>
public sealed record HotkeyEdges<TAction>(IReadOnlyList<TAction> Pressed, IReadOnlyList<TAction> Released);

/// <summary>
/// Hotkeys read from the key state instead of registered (D97): RegisterHotKey's WM_HOTKEY never arrives while Star Citizen
/// is in front, a key state query does (precedent D45). Pure: the key state comes in as a delegate, the timer, the
/// foreground window and the focus are <see cref="HotkeyService"/>'s job.
/// A hotkey fires on its key's press (up → down) while exactly its modifiers are down; holding fires nothing more. A key
/// with a second code (Numpad 5: <see cref="HotkeyParser.AlternateKey"/>) is down while either is (T14.3b). A hotkey set
/// with <c>reportsRelease</c> also reports its key's release (down → up) once its press has fired (T14.3b, K1: placeVr).
/// Generic in what a hotkey triggers: <see cref="HotkeyAction"/> for the settings' hotkeys, the scan probe's own keys
/// for the probe (T10.1b), which must not become settings.
/// </summary>
/// <param name="isKeyDown">Whether the virtual key is down now; GetAsyncKeyState in the app, a set of keys in tests.</param>
public sealed class HotkeyPoller<TAction>(Func<uint, bool> isKeyDown)
    where TAction : notnull
{
    // Source: https://learn.microsoft.com/en-us/windows/win32/inputdev/virtual-key-codes
    private const uint VK_SHIFT = 0x10;   // either Shift
    private const uint VK_CONTROL = 0x11; // either Ctrl
    private const uint VK_MENU = 0x12;    // either Alt
    private const uint VK_LWIN = 0x5B;    // the Windows keys have no shared code
    private const uint VK_RWIN = 0x5C;

    private readonly Dictionary<TAction, Hotkey> _hotkeys = [];

    // Actions whose key was down at the last poll, armed or not: a key held while switching to the game is no press.
    private readonly HashSet<TAction> _keyDown = [];

    // Actions that report their release, and those of them whose press fired and whose key is still down.
    private readonly HashSet<TAction> _reportsRelease = [];
    private readonly HashSet<TAction> _held = [];

    /// <summary>
    /// The hotkey of <paramref name="action"/>; null removes it. A key held now fires only on its next press: at the end of a
    /// recording the keys just recorded are still down.
    /// </summary>
    /// <param name="reportsRelease">Also report the key's release once its press has fired (<see cref="PollEdges"/>).</param>
    public void Set(TAction action, Hotkey? hotkey, bool reportsRelease = false)
    {
        _held.Remove(action);
        if (hotkey is null)
        {
            _hotkeys.Remove(action);
            _keyDown.Remove(action);
            _reportsRelease.Remove(action);
            return;
        }

        _hotkeys[action] = hotkey;
        if (reportsRelease)
        {
            _reportsRelease.Add(action);
        }
        else
        {
            _reportsRelease.Remove(action);
        }

        if (IsDown(hotkey))
        {
            _keyDown.Add(action);
        }
        else
        {
            _keyDown.Remove(action);
        }
    }

    /// <summary>Reads the keys once; returns what fires now, nothing while not <paramref name="armed"/>.</summary>
    public IReadOnlyList<TAction> Poll(bool armed) => PollEdges(armed).Pressed;

    /// <summary>
    /// Reads the keys once: the presses that fire now (none while not <paramref name="armed"/>) and the releases of hotkeys
    /// set with <c>reportsRelease</c> whose press fired. A release comes armed or not: a hold must end although the focus
    /// went to another program meanwhile.
    /// </summary>
    public HotkeyEdges<TAction> PollEdges(bool armed)
    {
        List<TAction> fired = [];
        List<TAction> released = [];
        if (_hotkeys.Count == 0)
        {
            return new(fired, released);
        }

        var modifiers = ModifiersDown();
        foreach (var (action, hotkey) in _hotkeys)
        {
            var down = IsDown(hotkey);
            var pressed = down && !_keyDown.Contains(action);
            if (down)
            {
                _keyDown.Add(action);
            }
            else
            {
                _keyDown.Remove(action);
            }

            // Exactly the saved modifiers, as RegisterHotKey did: Ctrl+Alt+Shift+L is not Ctrl+Alt+L.
            if (armed && pressed && modifiers == hotkey.Modifiers)
            {
                fired.Add(action);
                if (_reportsRelease.Contains(action))
                {
                    _held.Add(action);
                }
            }
            else if (!down && _held.Remove(action))
            {
                released.Add(action);
            }
        }

        return new(fired, released);
    }

    private bool IsDown(Hotkey hotkey) =>
        isKeyDown(hotkey.VirtualKey) || (HotkeyParser.AlternateKey(hotkey.VirtualKey) is { } alternate && isKeyDown(alternate));

    private HotkeyModifiers ModifiersDown()
    {
        var modifiers = HotkeyModifiers.None;
        if (isKeyDown(VK_CONTROL))
        {
            modifiers |= HotkeyModifiers.Control;
        }

        if (isKeyDown(VK_MENU))
        {
            modifiers |= HotkeyModifiers.Alt;
        }

        if (isKeyDown(VK_SHIFT))
        {
            modifiers |= HotkeyModifiers.Shift;
        }

        if (isKeyDown(VK_LWIN) || isKeyDown(VK_RWIN))
        {
            modifiers |= HotkeyModifiers.Win;
        }

        return modifiers;
    }
}
