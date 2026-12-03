using System.IO;
using System.Text.Json;

namespace AudioSwap;

public sealed record Settings
{
    public static readonly string DefaultPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AudioSwap", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public string? DeviceA { get; init; }
    public string? DeviceB { get; init; }
    public string Hotkey { get; init; } = AudioSwap.Hotkey.Default.ToString();
    public bool AutoStart { get; init; } = true;

    /// <summary>Device to switch to: B when A is active, otherwise A. Null when the pair is not configured.</summary>
    public string? NextDevice(string? currentId)
    {
        if (string.IsNullOrEmpty(DeviceA) || string.IsNullOrEmpty(DeviceB) || DeviceA == DeviceB)
            return null;
        return currentId == DeviceA ? DeviceB : DeviceA;
    }

    public static Settings Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path)) ?? new Settings();
        }
        catch (Exception e) when (e is IOException or JsonException)
        {
            return new Settings();
        }
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }
}
