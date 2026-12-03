using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace AudioSwap.Tests;

public class AutoStartTests
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "AudioSwap.Tests";

    [Fact]
    public void Enable_writes_quoted_path_and_disable_removes_it()
    {
        AutoStart.Set(true, @"C:\Apps\AudioSwap.exe", ValueName);
        Assert.Equal("\"C:\\Apps\\AudioSwap.exe\"", ReadValue());

        AutoStart.Set(false, @"C:\Apps\AudioSwap.exe", ValueName);
        Assert.Null(ReadValue());

        AutoStart.Set(false, @"C:\Apps\AudioSwap.exe", ValueName); // already gone: no throw
    }

    private static object? ReadValue()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(ValueName);
    }
}

/// <summary>Runs against the real Windows audio stack; restores the original default output.</summary>
public class AudioDevicesTests
{
    [Fact]
    public void Lists_active_outputs_with_id_and_name()
    {
        var devices = AudioDevices.List();

        Assert.NotEmpty(devices);
        Assert.All(devices, d =>
        {
            Assert.False(string.IsNullOrWhiteSpace(d.Id));
            Assert.False(string.IsNullOrWhiteSpace(d.Name));
        });
    }

    [Fact]
    public void Default_output_is_one_of_the_listed_outputs()
    {
        var current = AudioDevices.GetDefault();

        Assert.NotNull(current);
        Assert.Contains(current, AudioDevices.List());
    }

    [Fact]
    public void Toggle_switches_between_two_outputs_and_back()
    {
        var original = AudioDevices.GetDefault()!;
        var other = AudioDevices.List().FirstOrDefault(d => d.Id != original.Id);
        Assert.NotNull(other); // this machine needs two active outputs
        var settings = new Settings { DeviceA = original.Id, DeviceB = other.Id };

        try
        {
            AudioDevices.SetDefault(settings.NextDevice(AudioDevices.GetDefault()?.Id)!);
            Assert.Equal(other.Id, AudioDevices.GetDefault()?.Id);

            AudioDevices.SetDefault(settings.NextDevice(AudioDevices.GetDefault()?.Id)!);
            Assert.Equal(original.Id, AudioDevices.GetDefault()?.Id);
        }
        finally
        {
            AudioDevices.SetDefault(original.Id);
        }
    }

    [Fact]
    public void Unknown_device_id_throws_the_exception_TrayApp_handles() =>
        Assert.ThrowsAny<COMException>(() => AudioDevices.SetDefault("{0.0.0.00000000}.{00000000-0000-0000-0000-000000000000}"));
}
