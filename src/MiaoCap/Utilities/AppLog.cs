using System.IO;

namespace MiaoCap.Utilities;

public static class AppLog
{
    private static readonly object Sync = new();

    public static void Write(string message)
    {
        try
        {
            lock (Sync)
            {
                var directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "MiaoCap");
                Directory.CreateDirectory(directory);
                File.AppendAllText(
                    Path.Combine(directory, "runtime.log"),
                    $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
            }
        }
        catch
        {
            // Logging must never prevent the app from starting.
        }
    }
}
