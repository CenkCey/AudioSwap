using System.Runtime.InteropServices;
using System.Windows.Forms.Integration;

namespace AudioSwap;

/// <summary>Tray icon + global hotkey. Left click or hotkey switches output; right click opens the menu.</summary>
internal sealed class TrayApp : ApplicationContext
{
    private readonly NotifyIcon _tray;
    private readonly HotkeyListener _hotkey = new();
    private Settings _settings = Settings.Load(Settings.DefaultPath);
    private SettingsWindow? _window;

    public TrayApp()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Geçiş yap", null, (_, _) => SwitchOutput());
        menu.Items.Add("Ayarlar", null, (_, _) => ShowSettings());
        menu.Items.Add("Çıkış", null, (_, _) => ExitThread());

        _tray = new NotifyIcon { Icon = new Icon(typeof(TrayApp).Assembly.GetManifestResourceStream("app.ico")!, SystemInformation.SmallIconSize), ContextMenuStrip = menu, Visible = true };
        _tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) SwitchOutput(); };
        _hotkey.Pressed += SwitchOutput;

        AutoStart.Set(_settings.AutoStart, Application.ExecutablePath);
        RegisterHotkey();
        UpdateTooltip();
        if (_settings.NextDevice(null) is null) ShowSettings();
    }

    private void SwitchOutput()
    {
        var next = _settings.NextDevice(AudioDevices.GetDefault()?.Id);
        if (next is null)
        {
            ShowSettings();
            return;
        }

        try
        {
            AudioDevices.SetDefault(next);
        }
        catch (COMException)
        {
            Notify("Çıkışa geçilemedi. Cihaz bağlı mı?");
        }
        UpdateTooltip();
    }

    private void ShowSettings()
    {
        if (_window is not null)
        {
            _window.Activate();
            return;
        }

        _hotkey.Unregister(); // let the settings window capture the current shortcut
        _window = new SettingsWindow(_settings, AudioDevices.List(), AudioDevices.GetDefault());
        ElementHost.EnableModelessKeyboardInterop(_window); // WPF window inside the WinForms message loop
        _window.Closed += (_, _) =>
        {
            if (_window.Result is { } result) Apply(result);
            _window = null;
            RegisterHotkey();
        };
        _window.Show();
        _window.Activate();
    }

    private void Apply(Settings settings)
    {
        _settings = settings;
        _settings.Save(Settings.DefaultPath);
        AutoStart.Set(_settings.AutoStart, Application.ExecutablePath);
    }

    private void RegisterHotkey()
    {
        if (!Hotkey.TryParse(_settings.Hotkey, out var hotkey) || !_hotkey.Register(hotkey))
            Notify($"Kısayol kullanılamıyor: {_settings.Hotkey}");
    }

    private void UpdateTooltip()
    {
        var text = $"AudioSwap · {AudioDevices.GetDefault()?.Name ?? "—"}";
        _tray.Text = text.Length > 127 ? text[..127] : text;
    }

    private void Notify(string message) => _tray.ShowBalloonTip(3000, "AudioSwap", message, ToolTipIcon.Warning);

    protected override void ExitThreadCore()
    {
        _tray.Visible = false;
        _tray.Dispose();
        _hotkey.Dispose();
        base.ExitThreadCore();
    }
}
