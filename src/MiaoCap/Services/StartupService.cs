using System.IO;
using System.Reflection;
using Microsoft.Win32;

namespace MiaoCap.Services;

public sealed class StartupService
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "MiaoCap";

    public void Apply(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (key is null)
        {
            return;
        }

        if (!enabled)
        {
            key.DeleteValue(ValueName, false);
            return;
        }

        var executable = Path.ChangeExtension(Assembly.GetExecutingAssembly().Location, ".exe");
        key.SetValue(ValueName, $"\"{executable}\"");
    }
}
