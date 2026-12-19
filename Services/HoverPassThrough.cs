using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;

namespace AStatus.Services;

/// <summary>
/// 鼠标悬停时让状态条变透明，但保留鼠标事件（不穿透）。
/// 接口：每帧调用 <see cref="Update"/>，传入是否启用该行为；返回状态条应有的不透明度。
/// 说明：早期版本会让窗口完全穿透（WS_EX_TRANSPARENT），但那会导致用户无法再点中状态条进行拖动，
/// 因此改为只调整视觉透明度，交互始终可用。
/// </summary>
public sealed class HoverPassThrough
{
    private readonly Window _window;

    public HoverPassThrough(Window window) => _window = window;

    /// <summary>
    /// 返回状态条当前应有的不透明度。鼠标在窗口内且行为启用时返回 0，否则返回 <paramref name="normalOpacity"/>。
    /// </summary>
    public double Update(bool enabled, double normalOpacity)
    {
        if (!enabled) return normalOpacity;

        var handle = _window.TryGetPlatformHandle()?.Handle ?? IntPtr.Zero;
        if (handle == IntPtr.Zero || !IsCursorInside(handle)) return normalOpacity;

        return 0d;
    }

    private static bool IsCursorInside(IntPtr handle)
    {
        if (!GetCursorPos(out var cursor)) return false;
        if (!GetWindowRect(handle, out var rect)) return false;
        return cursor.X >= rect.Left && cursor.X < rect.Right
            && cursor.Y >= rect.Top && cursor.Y < rect.Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out NativePoint point);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out NativeRect rect);
}
