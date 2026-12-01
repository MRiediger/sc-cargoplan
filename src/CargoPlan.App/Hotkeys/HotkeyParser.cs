using System.Diagnostics.CodeAnalysis;

namespace CargoPlan.App.Hotkeys;

/// <summary>
/// Reads a hotkey from settings.json ("Ctrl+Alt+L") or from keys pressed in the settings window (T4.4), with the same
/// rules and reasons either way. Pure functions; registering is <see cref="HotkeyService"/>'s job.
/// Own small key table instead of WPF's KeyGestureConverter: our own error reasons for the notice line, and
/// only keys that make sense next to a game (D17).
/// </summary>
public static class HotkeyParser
{
    /// <summary>Modifier names in canonical order, as <see cref="Hotkey.ToString"/> writes them.</summary>
    public static IReadOnlyList<(string Name, HotkeyModifiers Flag)> ModifierNames { get; } =
    [
        ("Ctrl", HotkeyModifiers.Control),
        ("Alt", HotkeyModifiers.Alt),
        ("Shift", HotkeyModifiers.Shift),
        ("Win", HotkeyModifiers.Win),
    ];

    // Ctrl, Alt or Win must be part of it: a polled key reaches the game too (D97), so a bare key or Shift+key (a capital
    // letter) would fire while typing in Star Citizen's chat. F keys are the exception (D104): they type nothing, and the
    // game opens its own panels with them (F1 mobiGlas, F2 starmap). So is the numpad (T14.3b, D35/D104 addenda): the
    // VR player recenters on Numpad 5 without looking for a combination (S14.0 G4).
    private const HotkeyModifiers RequiredModifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt | HotkeyModifiers.Win;

    // Source: https://learn.microsoft.com/en-us/windows/win32/inputdev/virtual-key-codes
    private const uint VK_CLEAR = 0x0C;   // Numpad 5 with NumLock off
    private const uint VK_PAUSE = 0x13;
    private const uint VK_SPACE = 0x20;
    private const uint VK_PRIOR = 0x21; // Page up
    private const uint VK_NEXT = 0x22;  // Page down
    private const uint VK_END = 0x23;
    private const uint VK_HOME = 0x24;
    private const uint VK_INSERT = 0x2D;
    private const uint VK_DELETE = 0x2E;
    private const uint VK_0 = 0x30;     // '0'..'9' are 0x30..0x39
    private const uint VK_A = 0x41;     // 'A'..'Z' are 0x41..0x5A
    private const uint VK_NUMPAD0 = 0x60; // Num0..Num9 are 0x60..0x69 with NumLock on
    private const uint VK_NUMPAD5 = 0x65;
    private const uint VK_MULTIPLY = 0x6A;
    private const uint VK_ADD = 0x6B;
    private const uint VK_SUBTRACT = 0x6D;
    private const uint VK_DECIMAL = 0x6E;
    private const uint VK_DIVIDE = 0x6F;
    private const uint VK_F1 = 0x70;    // F1..F24 are 0x70..0x87
    private const uint VK_F12 = 0x7B;
    private const uint VK_SCROLL = 0x91;
    private const int FunctionKeyCount = 24;

    /// <summary>
    /// Keys refused with a reason of their own, typed or pressed. F12: by convention the debugger's key; RegisterHotKey's
    /// rule (Remarks of nf-winuser-registerhotkey) no longer binds a polled hotkey (D97), the convention stays (F15).
    /// Space (D35 addendum, D97): a core Star Citizen key the polled hotkey can't take from the game, and Alt+Space opens
    /// the window menu. Esc needs no entry: it cancels the recording and isn't in the key table.
    /// </summary>
    private static readonly Dictionary<uint, (string Name, string Reason)> ReservedKeys = new()
    {
        [VK_F12] = ("F12", "F12 is reserved for debuggers by Windows"),
        [VK_SPACE] = ("Space", "Space is reserved: it is a core Star Citizen key, and Alt+Space opens the window menu"),
    };

    /// <summary>Canonical key name → virtual-key code; lookup ignores case.</summary>
    private static readonly Dictionary<string, uint> Keys = BuildKeys();

    private static readonly Dictionary<uint, string> KeyNames = Keys.ToDictionary(k => k.Value, k => k.Key);

    /// <summary>
    /// "Ctrl+Alt+L" or "F3" → modifiers plus key. Case and spaces around '+' don't matter.
    /// Invalid → false and a reason for the notice line.
    /// </summary>
    public static bool TryParse(string text, [NotNullWhen(true)] out Hotkey? hotkey, [NotNullWhen(false)] out string? error)
    {
        var (reason, parsed) = Parse(text);
        if (parsed is not null)
        {
            (hotkey, error) = (parsed, null);
            return true;
        }

        (hotkey, error) = (null, reason!); // Parse returns exactly one of the two.
        return false;
    }

    /// <summary>
    /// Keys pressed in the settings window (T4.4): the same checks as <see cref="TryParse"/>, in the same order, with the
    /// same reasons, so Shift+L, F12 and Space are refused alike whether typed or pressed.
    /// </summary>
    public static bool TryCreate(HotkeyModifiers modifiers, uint virtualKey, [NotNullWhen(true)] out Hotkey? hotkey, [NotNullWhen(false)] out string? error)
    {
        // Numpad 5 with NumLock off is VK_CLEAR: the same key, so the same hotkey (S14.0 G4).
        virtualKey = virtualKey == VK_CLEAR ? VK_NUMPAD5 : virtualKey;
        var (reason, created) = ReservedKeys.TryGetValue(virtualKey, out var reserved) ? (reserved.Reason, null)
            : !KeyNames.ContainsKey(virtualKey) ? (UnknownKeyReason(null), null)
            : Check(modifiers, virtualKey);
        if (created is not null)
        {
            (hotkey, error) = (created, null);
            return true;
        }

        (hotkey, error) = (null, reason!); // Each branch gives exactly one of the two.
        return false;
    }

    /// <summary>Canonical name of a key from the table, e.g. "L", "F5", "PageUp".</summary>
    public static string KeyName(uint virtualKey) => KeyNames[virtualKey];

    /// <summary>
    /// The second code of a key that has one: Numpad 5 is VK_NUMPAD5 with NumLock on and VK_CLEAR with it off (S14.0 G4).
    /// The other numpad digits have none of their own: with NumLock off they are the navigation keys' codes
    /// (Num8 = VK_UP), which GetAsyncKeyState can't tell apart, so they fire only with NumLock on.
    /// </summary>
    public static uint? AlternateKey(uint virtualKey) => virtualKey == VK_NUMPAD5 ? VK_CLEAR : null;

    private static (string? Error, Hotkey? Hotkey) Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return ("the text is empty", null);
        }

        var parts = text.Split('+', StringSplitOptions.TrimEntries);
        if (parts.Any(p => p.Length == 0))
        {
            return ("it has an empty part between '+' signs", null);
        }

        var modifiers = HotkeyModifiers.None;
        foreach (var part in parts[..^1])
        {
            if (FindModifier(part) is not { } flag)
            {
                return (Keys.ContainsKey(part)
                    ? $"only one key is allowed, after the modifiers (\"{part}\")"
                    : $"unknown modifier \"{part}\" (use Ctrl, Alt, Shift, Win)", null);
            }

            if (modifiers.HasFlag(flag))
            {
                return ($"\"{part}\" appears twice", null);
            }

            modifiers |= flag;
        }

        var key = parts[^1];
        if (FindModifier(key) is not null)
        {
            return ("there is no key after the modifiers", null);
        }

        if (ReservedKeys.Values.FirstOrDefault(r => key.Equals(r.Name, StringComparison.OrdinalIgnoreCase)).Reason is { } reservedReason)
        {
            return (reservedReason, null);
        }

        if (!Keys.TryGetValue(key, out var virtualKey))
        {
            return (UnknownKeyReason(key), null);
        }

        return Check(modifiers, virtualKey);
    }

    /// <param name="key">As typed; null for a pressed key, which has no name of ours.</param>
    private static string UnknownKeyReason(string? key) =>
        $"unknown key{(key is null ? "" : $" \"{key}\"")} (use A-Z, 0-9, F1-F11, F13-F24, Num0-Num9, NumAdd, NumSubtract, NumMultiply, NumDivide, NumDecimal, Pause, ScrollLock, Insert, Delete, Home, End, PageUp, PageDown)";

    /// <summary>
    /// The rule both ways share once the key is known: Ctrl, Alt or Win must be part of it, unless it is an F key (D104) or
    /// on the numpad (T14.3b). Shift alone with a numpad key is refused: Windows turns Shift+numpad into the key with
    /// NumLock off and lets Shift go, so the combination wouldn't fire as saved.
    /// </summary>
    private static (string? Error, Hotkey? Hotkey) Check(HotkeyModifiers modifiers, uint virtualKey) =>
        (modifiers & RequiredModifiers) != HotkeyModifiers.None ? (null, new Hotkey(modifiers, virtualKey))
            : IsNumpadKey(virtualKey) && modifiers.HasFlag(HotkeyModifiers.Shift)
                ? ("Shift alone doesn't work with the numpad, since Windows turns it into the key with NumLock off; use the key alone or with Ctrl, Alt or Win", null)
            : IsFunctionKey(virtualKey) || IsNumpadKey(virtualKey) ? (null, new Hotkey(modifiers, virtualKey))
            : ("it needs Ctrl, Alt or Win unless it is an F key or on the numpad, since the key reaches the game too", null);

    private static bool IsFunctionKey(uint virtualKey) => virtualKey is >= VK_F1 and < VK_F1 + FunctionKeyCount;

    private static bool IsNumpadKey(uint virtualKey) => virtualKey is >= VK_NUMPAD0 and <= VK_DIVIDE;

    private static HotkeyModifiers? FindModifier(string name)
    {
        foreach (var (modifierName, flag) in ModifierNames)
        {
            if (name.Equals(modifierName, StringComparison.OrdinalIgnoreCase))
            {
                return flag;
            }
        }

        return null;
    }

    private static Dictionary<string, uint> BuildKeys()
    {
        Dictionary<string, uint> keys = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Space"] = VK_SPACE,
            ["Pause"] = VK_PAUSE,
            ["ScrollLock"] = VK_SCROLL,
            ["Insert"] = VK_INSERT,
            ["Delete"] = VK_DELETE,
            ["Home"] = VK_HOME,
            ["End"] = VK_END,
            ["PageUp"] = VK_PRIOR,
            ["PageDown"] = VK_NEXT,
        };

        for (var i = 0u; i < 26; i++)
        {
            keys[((char)('A' + i)).ToString()] = VK_A + i;
        }

        for (var i = 0u; i < 10; i++)
        {
            keys[i.ToString()] = VK_0 + i;
        }

        for (var i = 0u; i < FunctionKeyCount; i++)
        {
            keys[$"F{i + 1}"] = VK_F1 + i;
        }

        // WPF's Key names without "Pad"; the operators spelled out, since '+' separates the parts.
        for (var i = 0u; i < 10; i++)
        {
            keys[$"Num{i}"] = VK_NUMPAD0 + i;
        }

        keys["NumMultiply"] = VK_MULTIPLY;
        keys["NumAdd"] = VK_ADD;
        keys["NumSubtract"] = VK_SUBTRACT;
        keys["NumDecimal"] = VK_DECIMAL;
        keys["NumDivide"] = VK_DIVIDE;

        foreach (var (name, _) in ReservedKeys.Values)
        {
            keys.Remove(name);
        }

        return keys;
    }
}
