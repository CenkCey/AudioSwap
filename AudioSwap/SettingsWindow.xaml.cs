using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using WpfComboBox = System.Windows.Controls.ComboBox;
using WpfKeyEventArgs = System.Windows.Input.KeyEventArgs;

namespace AudioSwap;

/// <summary>Fluent settings window: pick the two outputs, the shortcut and auto start.</summary>
public partial class SettingsWindow : Window
{
    private readonly Settings _settings;
    private Hotkey _hotkey;

    /// <summary>Saved settings, or null when the window was closed without saving.</summary>
    public Settings? Result { get; private set; }

    public SettingsWindow(Settings settings, IReadOnlyList<AudioDevice> devices, AudioDevice? active)
    {
        InitializeComponent();
        _settings = settings;
        _hotkey = Hotkey.TryParse(settings.Hotkey, out var hotkey) ? hotkey : Hotkey.Default;
        Icon = BitmapFrame.Create(typeof(SettingsWindow).Assembly.GetManifestResourceStream("app.ico")!);

        ShowActive(active);
        // First run: suggest the active output as A and the next one as B.
        var deviceA = NullIfEmpty(settings.DeviceA) ?? active?.Id;
        Fill(DeviceA, devices, deviceA);
        Fill(DeviceB, devices, NullIfEmpty(settings.DeviceB) ?? devices.FirstOrDefault(d => d.Id != deviceA)?.Id);
        HotkeyBox.Text = _hotkey.ToString();
        AutoStartSwitch.IsChecked = settings.AutoStart;
    }

    private void ShowActive(AudioDevice? active)
    {
        ActiveName.Text = active?.Name ?? "Çıkış yok";
        ActiveBadgeText.Text = active?.Id == _settings.DeviceA ? "A" : active?.Id == _settings.DeviceB ? "B" : "";
        ActiveBadge.Visibility = ActiveBadgeText.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void HotkeyBox_PreviewKeyDown(object sender, WpfKeyEventArgs e)
    {
        // A shortcut needs a modifier; plain Tab/Enter/Esc keep their usual meaning.
        if (Keyboard.Modifiers == ModifierKeys.None) return;

        e.Handled = true;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        var pressed = new Hotkey((Keys)KeyInterop.VirtualKeyFromKey(key) | ToFormsModifiers(Keyboard.Modifiers));
        if (!pressed.IsValid) return;
        _hotkey = pressed;
        HotkeyBox.Text = pressed.ToString();
    }

    private void HotkeyBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => HotkeyBox.Text = "Tuşlara bas…";

    private void HotkeyBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => HotkeyBox.Text = _hotkey.ToString();

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceA.SelectedItem is not AudioDevice a || DeviceB.SelectedItem is not AudioDevice b)
        {
            ShowError("İki çıkışı da seç.");
            return;
        }
        if (a.Id == b.Id)
        {
            ShowError("İki farklı çıkış seç.");
            return;
        }

        Result = _settings with { DeviceA = a.Id, DeviceB = b.Id, Hotkey = _hotkey.ToString(), AutoStart = AutoStartSwitch.IsChecked == true };
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }

    private static void Fill(WpfComboBox list, IReadOnlyList<AudioDevice> devices, string? selectedId)
    {
        var items = devices.ToList();
        var selected = items.FirstOrDefault(d => d.Id == selectedId);
        if (selected is null && selectedId is not null)
        {
            selected = new AudioDevice(selectedId, "(bağlı değil)");
            items.Add(selected);
        }
        list.ItemsSource = items;
        list.SelectedItem = selected;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private static Keys ToFormsModifiers(ModifierKeys modifiers) =>
        (modifiers.HasFlag(ModifierKeys.Control) ? Keys.Control : Keys.None)
        | (modifiers.HasFlag(ModifierKeys.Alt) ? Keys.Alt : Keys.None)
        | (modifiers.HasFlag(ModifierKeys.Shift) ? Keys.Shift : Keys.None);
}
