using System.Runtime.InteropServices;

namespace AudioSwap;

/// <summary>A global shortcut: one key plus at least one of Ctrl, Alt, Shift. Text form: "Ctrl+Alt+F1".</summary>
public readonly record struct Hotkey(Keys KeyData)
{
    public static readonly Hotkey Default = new(Keys.Control | Keys.Alt | Keys.F1);

    public Keys Key => KeyData & Keys.KeyCode;
    public Keys Modifiers => KeyData & Keys.Modifiers;

    public bool IsValid => Modifiers != Keys.None && Key != Keys.None && !IsModifierKey(Key);

    public override string ToString()
    {
        var parts = new List<string>(4);
        if (Modifiers.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (Modifiers.HasFlag(Keys.Alt)) parts.Add("Alt");
        if (Modifiers.HasFlag(Keys.Shift)) parts.Add("Shift");
        parts.Add(Key.ToString());
        return string.Join("+", parts);
    }

    public static bool TryParse(string? text, out Hotkey hotkey)
    {
        hotkey = default;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var modifiers = Keys.None;
        var key = Keys.None;
        foreach (var token in text.Split('+', StringSplitOptions.TrimEntries))
        {
            switch (token.ToLowerInvariant())
            {
                case "ctrl": modifiers |= Keys.Control; break;
                case "alt": modifiers |= Keys.Alt; break;
                case "shift": modifiers |= Keys.Shift; break;
                default:
                    if (key != Keys.None || char.IsDigit(token.FirstOrDefault())
                        || !Enum.TryParse(token, ignoreCase: true, out key) || !Enum.IsDefined(key))
                        return false;
                    break;
            }
        }

        hotkey = new Hotkey(modifiers | key);
        return hotkey.IsValid;
    }

    private static bool IsModifierKey(Keys key) => key is Keys.ControlKey or Keys.LControlKey or Keys.RControlKey
        or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey or Keys.Menu or Keys.LMenu or Keys.RMenu
        or Keys.LWin or Keys.RWin;
}

/// <summary>Registers one system-wide hotkey and raises <see cref="Pressed"/> when it fires.</summary>
public sealed class HotkeyListener : NativeWindow, IDisposable
{
    private const int WmHotkey = 0x0312;
    private const int HotkeyId = 1;
    private const uint ModAlt = 0x1, ModControl = 0x2, ModShift = 0x4, ModNoRepeat = 0x4000;

    private bool _registered;

    public event Action? Pressed;

    public HotkeyListener() => CreateHandle(new CreateParams());

    /// <summary>Replaces the current hotkey. Returns false when another app already owns the combination.</summary>
    public bool Register(Hotkey hotkey)
    {
        Unregister();
        _registered = RegisterHotKey(Handle, HotkeyId, ToNativeModifiers(hotkey.Modifiers), (uint)hotkey.Key);
        return _registered;
    }

    public void Unregister()
    {
        if (_registered) UnregisterHotKey(Handle, HotkeyId);
        _registered = false;
    }

    public void Dispose()
    {
        Unregister();
        DestroyHandle();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey) Pressed?.Invoke();
        base.WndProc(ref m);
    }

    private static uint ToNativeModifiers(Keys modifiers) => ModNoRepeat
        | (modifiers.HasFlag(Keys.Control) ? ModControl : 0)
        | (modifiers.HasFlag(Keys.Alt) ? ModAlt : 0)
        | (modifiers.HasFlag(Keys.Shift) ? ModShift : 0);

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
