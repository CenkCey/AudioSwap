namespace AudioSwap.Tests;

public class SettingsTests
{
    [Theory]
    [InlineData("a", "a", "b", "b")]     // A active -> B
    [InlineData("b", "a", "b", "a")]     // B active -> A
    [InlineData("other", "a", "b", "a")] // neither active -> A
    [InlineData(null, "a", "b", "a")]    // no default device -> A
    [InlineData("a", "a", "a", null)]    // same device twice -> nothing
    [InlineData("a", null, "b", null)]   // A missing -> nothing
    [InlineData("a", "a", "", null)]     // B missing -> nothing
    public void NextDevice_picks_the_other_output(string? current, string? a, string? b, string? expected) =>
        Assert.Equal(expected, new Settings { DeviceA = a, DeviceB = b }.NextDevice(current));

    [Fact]
    public void Defaults_are_ctrl_alt_f1_and_auto_start_on()
    {
        var settings = new Settings();
        Assert.Equal("Ctrl+Alt+F1", settings.Hotkey);
        Assert.True(settings.AutoStart);
    }

    [Fact]
    public void Save_then_load_returns_same_settings()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "settings.json");
        var saved = new Settings { DeviceA = "{0.0.0}.{a}", DeviceB = "{0.0.0}.{b}", Hotkey = "Shift+Alt+K", AutoStart = false };

        saved.Save(path);

        Assert.Equal(saved, Settings.Load(path));
        Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
    }

    [Fact]
    public void Load_missing_file_returns_defaults() =>
        Assert.Equal(new Settings(), Settings.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json")));

    [Fact]
    public void Load_corrupt_file_returns_defaults()
    {
        var path = Path.GetTempFileName();
        File.WriteAllText(path, "{ not json");

        Assert.Equal(new Settings(), Settings.Load(path));
        File.Delete(path);
    }
}
