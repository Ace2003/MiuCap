using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MiaoCap.Utilities;

namespace MiaoCap.Services;

public sealed class TrayService : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly Bitmap _bitmap;
    private readonly IntPtr _iconHandle;
    private readonly Icon? _ownedIcon;
    private bool _disposed;

    public TrayService(Action showMiao, Action capture, Action exit, bool showBalloonTip = false)
    {
        _bitmap = CreateMiuBitmap();
        _iconHandle = _bitmap.GetHbitmap();
        _ownedIcon = ExtractMiuIcon();
        _notifyIcon = new NotifyIcon
        {
            Icon = _ownedIcon ?? Icon.FromHandle(_iconHandle),
            Text = "Miu Cap",
            Visible = true,
            ContextMenuStrip = CreateMenu(showMiao, capture, exit)
        };
        _notifyIcon.DoubleClick += (_, _) => showMiao();
        if (showBalloonTip)
        {
            _notifyIcon.ShowBalloonTip(1800, "Miu Cap", "Miu Cap is running in the system tray.", ToolTipIcon.Info);
        }
    }

    internal bool IsIconVisible => _notifyIcon.Visible;

    private static Icon? ExtractMiuIcon()
    {
        try
        {
            var executablePath = Environment.ProcessPath;
            return string.IsNullOrWhiteSpace(executablePath) ? null : Icon.ExtractAssociatedIcon(executablePath);
        }
        catch
        {
            return null;
        }
    }

    private static ContextMenuStrip CreateMenu(Action showMiao, Action capture, Action exit)
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(Strings.Get("ShowMiao"), null, (_, _) => showMiao());
        menu.Items.Add(Strings.Get("Capture"), null, (_, _) => capture());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.Get("Exit"), null, (_, _) => exit());
        return menu;
    }

    private static Bitmap CreateMiuBitmap()
    {
        var bitmap = new Bitmap(32, 32);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        using var body = new SolidBrush(Color.FromArgb(10, 26, 43));
        using var panel = new SolidBrush(Color.FromArgb(16, 43, 66));
        using var frost = new SolidBrush(Color.FromArgb(234, 251, 255));
        using var ice = new SolidBrush(Color.FromArgb(154, 231, 255));
        using var dark = new SolidBrush(Color.FromArgb(9, 23, 38));
        using var red = new SolidBrush(Color.FromArgb(255, 95, 120));
        using var border = new Pen(Color.FromArgb(117, 216, 250), 1.4f);
        using var lightBorder = new Pen(Color.FromArgb(201, 244, 255), 1.2f);

        using var path = new GraphicsPath();
        const int radius = 7;
        path.AddArc(2, 4, radius * 2, radius * 2, 180, 90);
        path.AddArc(24, 4, radius * 2, radius * 2, 270, 90);
        path.AddArc(24, 21, radius * 2, radius * 2, 0, 90);
        path.AddArc(2, 21, radius * 2, radius * 2, 90, 90);
        path.CloseFigure();
        graphics.FillPath(body, path);
        graphics.DrawPath(border, path);

        graphics.FillEllipse(frost, 8, 2, 17, 14);
        graphics.FillPolygon(ice, new[] { new Point(10, 6), new Point(7, 0), new Point(15, 4) });
        graphics.FillPolygon(ice, new[] { new Point(21, 4), new Point(27, 0), new Point(25, 8) });
        graphics.FillPolygon(dark, new[] { new Point(17, 7), new Point(23, 6), new Point(20, 11) });

        using var tail = new Pen(Color.FromArgb(201, 244, 255), 3f);
        graphics.DrawArc(tail, 0, 10, 15, 18, 40, 250);
        using var tailHighlight = new Pen(Color.FromArgb(234, 251, 255), 1.2f);
        graphics.DrawArc(tailHighlight, 0, 10, 15, 18, 40, 250);

        graphics.FillEllipse(panel, 6, 11, 21, 16);
        graphics.DrawLines(lightBorder, new[] { new Point(9, 16), new Point(9, 13), new Point(12, 13), new Point(12, 16) });
        graphics.FillEllipse(red, 21, 14, 5, 5);
        graphics.DrawEllipse(lightBorder, 25, 8, 5, 5);
        graphics.DrawLine(lightBorder, 27, 13, 27, 16);
        graphics.FillPolygon(ice, new[]
        {
            new Point(27, 15), new Point(28, 17), new Point(30, 18), new Point(28, 19),
            new Point(27, 21), new Point(26, 19), new Point(24, 18), new Point(26, 17)
        });
        return bitmap;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _ownedIcon?.Dispose();
        NativeMethods.DestroyIcon(_iconHandle);
        _bitmap.Dispose();
        _disposed = true;
    }
}
