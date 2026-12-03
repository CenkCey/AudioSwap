using Microsoft.Win32;

namespace AudioSwap;

/// <summary>Starts the app with Windows through the current user's Run key.</summary>
public static class AutoStart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static void Set(bool enabled, string exePath, string valueName = "AudioSwap")
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled)
            key.SetValue(valueName, $"\"{exePath}\"");
        else
            key.DeleteValue(valueName, throwOnMissingValue: false);
    }
}
