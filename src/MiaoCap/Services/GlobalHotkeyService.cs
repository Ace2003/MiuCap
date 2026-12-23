using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using MiaoCap.Core;
using MiaoCap.Utilities;

namespace MiaoCap.Services;

public sealed class GlobalHotkeyService : IDisposable
{
    private readonly IntPtr _hwnd;
    private readonly HwndSource? _source;
    private readonly Dictionary<int, Action> _actions = new();
    private bool _disposed;

    public GlobalHotkeyService(Window window)
    {
        _hwnd = new WindowInteropHelper(window).Handle;
        _source = HwndSource.FromHwnd(_hwnd);
        AppLog.Write($"GlobalHotkeyService hwnd={_hwnd} source={_source is not null}");
        if (_source is not null)
        {
            _source.AddHook(HwndHook);
        }
    }

    public bool Register(int id, HotkeyDefinition hotkey, Action action)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(GlobalHotkeyService));
        }

        var modifiers = ToNativeModifiers(hotkey.Modifiers) | NativeMethods.ModNoRepeat;
        if (!NativeMethods.RegisterHotKey(_hwnd, id, modifiers, (uint)hotkey.Key))
        {
            AppLog.Write($"RegisterHotKey failed id={id} hotkey={hotkey} error={Marshal.GetLastWin32Error()}");
            return false;
        }

        _actions[id] = action;
        AppLog.Write($"RegisterHotKey ok id={id} hotkey={hotkey}");
        return true;
    }

    public void UnregisterAll()
    {
        foreach (var id in _actions.Keys)
        {
            NativeMethods.UnregisterHotKey(_hwnd, id);
        }

        _actions.Clear();
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == NativeMethods.WmHotkey)
        {
            var id = wParam.ToInt32();
            AppLog.Write($"WM_HOTKEY received id={id}");
            if (_actions.TryGetValue(id, out var action))
            {
                Dispatcher.CurrentDispatcher.BeginInvoke(() =>
                {
                    AppLog.Write($"WM_HOTKEY dispatch id={id}");
                    action();
                });
                handled = true;
            }
        }

        return IntPtr.Zero;
    }

    private static uint ToNativeModifiers(HotkeyModifiers modifiers)
    {
        var native = 0u;
        if (modifiers.HasFlag(HotkeyModifiers.Alt)) native |= NativeMethods.ModAlt;
        if (modifiers.HasFlag(HotkeyModifiers.Control)) native |= NativeMethods.ModControl;
        if (modifiers.HasFlag(HotkeyModifiers.Shift)) native |= NativeMethods.ModShift;
        if (modifiers.HasFlag(HotkeyModifiers.Win)) native |= NativeMethods.ModWin;
        return native;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        UnregisterAll();
        _source?.RemoveHook(HwndHook);
        _disposed = true;
    }
}
