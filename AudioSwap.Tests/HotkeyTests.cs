using System.Runtime.InteropServices;

namespace AudioSwap.Tests;

public class HotkeyTests
{
    [Theory]
    [InlineData("Ctrl+Alt+F1")]
    [InlineData("Ctrl+Shift+K")]
    [InlineData("Alt+D1")]
    [InlineData("Ctrl+Alt+Shift+F12")]
    public void Text_round_trips(string text)
    {
        Assert.True(Hotkey.TryParse(text, out var hotkey));
        Assert.Equal(text, hotkey.ToString());
    }

    [Fact]
    public void Parse_ignores_case_and_spaces()
    {
        Assert.True(Hotkey.TryParse(" ctrl + ALT + f1 ", out var hotkey));
        Assert.Equal(Hotkey.Default, hotkey);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("F1")]             // no modifier
    [InlineData("Ctrl+Alt")]       // no key
    [InlineData("Ctrl+F1+F2")]     // two keys
    [InlineData("Ctrl+5")]         // numeric enum value
    [InlineData("Ctrl+Nope")]      // unknown key
    [InlineData("Ctrl+ControlKey")] // modifier as key
    [InlineData("Ctrl++F1")]       // empty token
    public void Invalid_text_is_rejected(string? text) => Assert.False(Hotkey.TryParse(text, out _));

    [Fact]
    public void Modifier_only_key_press_is_invalid() =>
        Assert.False(new Hotkey(Keys.Control | Keys.ControlKey).IsValid);
}

public class HotkeyListenerTests
{
    private static readonly Hotkey TestHotkey = new(Keys.Control | Keys.Alt | Keys.Shift | Keys.F12);

    [Fact]
    public void Same_combination_cannot_be_registered_twice()
    {
        using var first = new HotkeyListener();
        using var second = new HotkeyListener();

        Assert.True(first.Register(TestHotkey));
        Assert.False(second.Register(TestHotkey));

        first.Unregister();
        Assert.True(second.Register(TestHotkey));
    }

    [Fact]
    public void Pressing_the_combination_raises_Pressed()
    {
        using var listener = new HotkeyListener();
        var pressed = false;
        listener.Pressed += () => pressed = true;
        Assert.True(listener.Register(TestHotkey));

        byte[] keys = [(byte)Keys.ControlKey, (byte)Keys.Menu, (byte)Keys.ShiftKey, (byte)Keys.F12];
        foreach (var key in keys) keybd_event(key, 0, 0, 0);
        foreach (var key in keys.Reverse()) keybd_event(key, 0, KeyUp, 0);

        var deadline = DateTime.UtcNow.AddSeconds(2);
        while (!pressed && DateTime.UtcNow < deadline)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
        Assert.True(pressed);
    }

    private const uint KeyUp = 0x2;

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, nuint extraInfo);
}
