using System.Windows.Forms;
using MiaoCap.Core;
using MiaoCap.Utilities;
using MiaoCap.Views;

namespace MiaoCap.Services;

public sealed class RegionSelectionService
{
    public Task<CaptureRegion?> SelectAsync()
    {
        AppLog.Write("RegionSelectionService.SelectAsync enter");
        var completion = new TaskCompletionSource<CaptureRegion?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var screens = Screen.AllScreens;
        AppLog.Write($"RegionSelectionService screens={screens.Length}");
        var windows = screens
            .Select(screen => new RegionSelectionWindow(screen.Bounds))
            .ToList();
        AppLog.Write($"RegionSelectionService windows={windows.Count}");

        EventHandler<CaptureRegion?>? handler = null;
        handler = (_, region) =>
        {
            if (!completion.TrySetResult(region))
            {
                return;
            }

            foreach (var window in windows)
            {
                window.SelectionCompleted -= handler;
                if (window.IsVisible)
                {
                    window.Close();
                }
            }
        };

        foreach (var window in windows)
        {
            window.SelectionCompleted += handler;
        }

        foreach (var window in windows)
        {
            AppLog.Write($"RegionSelectionService showing {window.Title}");
            window.Show();
            AppLog.Write($"RegionSelectionService shown visible={window.IsVisible}");
        }

        return completion.Task;
    }
}
