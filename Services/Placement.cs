using AStatus.Models;

namespace AStatus.Services;

/// <summary>屏幕工作区的物理像素描述。与 Avalonia 脱钩，便于测试。</summary>
public readonly record struct WorkArea(int X, int Y, int Width, int Height);

/// <summary>窗口在屏幕上的物理像素矩形。</summary>
public readonly record struct WindowRect(int X, int Y, int Width, int Height);

/// <summary>当前使用的屏幕及其 DPI 缩放。</summary>
public readonly record struct ScreenInfo(WorkArea WorkArea, double Scaling);

/// <summary>
/// 状态条的停靠几何。纯函数集合：输入屏幕信息与配置，输出窗口矩形与吸附判定。
/// 所有坐标均为物理像素；DIP 换算只在内部发生。
/// </summary>
public static class Placement
{
    /// <summary>松手时距屏幕上下边缘小于此值（DIP）即吸附。</summary>
    public const double SnapDistanceDip = 48;

    /// <summary>计算状态条在指定停靠模式下的窗口矩形。</summary>
    public static WindowRect Resolve(ScreenInfo screen, AppSettings settings, DockMode dock)
    {
        var work = screen.WorkArea;
        var scale = screen.Scaling;

        var maxWidthPx = work.Width - settings.EdgeMargin * 2 * scale;
        var widthPx = Math.Min(settings.Width * scale, maxWidthPx);
        var heightPx = settings.Height * scale;

        var x = work.X + (work.Width - widthPx) / 2;
        double y;

        switch (dock)
        {
            case DockMode.Top:
                y = work.Y + settings.EdgeMargin * scale;
                break;
            case DockMode.Bottom:
                y = work.Y + work.Height - heightPx - settings.EdgeMargin * scale;
                break;
            default:
                x = settings.FreeX < 0 ? x : settings.FreeX;
                y = settings.FreeY < 0
                    ? work.Y + settings.EdgeMargin * scale
                    : settings.FreeY;
                break;
        }

        return ClampToWorkArea(new WindowRect((int)x, (int)y, (int)widthPx, (int)heightPx), work);
    }

    /// <summary>拖动松手后，判定应吸附到哪一边。距上下边缘在阈值内则吸附，否则保持自由位置。</summary>
    public static DockMode SnapDecision(ScreenInfo screen, AppSettings settings, int windowTopPx)
    {
        var work = screen.WorkArea;
        var scale = screen.Scaling;
        var threshold = SnapDistanceDip * scale;

        var topY = work.Y + settings.EdgeMargin * scale;
        var bottomY = work.Y + work.Height - settings.Height * scale - settings.EdgeMargin * scale;

        if (Math.Abs(windowTopPx - topY) <= threshold) return DockMode.Top;
        if (Math.Abs(windowTopPx - bottomY) <= threshold) return DockMode.Bottom;
        return DockMode.Free;
    }

    /// <summary>把矩形限制在工作区内，确保窗口完整可见。</summary>
    public static WindowRect ClampToWorkArea(WindowRect rect, WorkArea work)
    {
        var maxX = Math.Max(work.X, work.X + work.Width - rect.Width);
        var maxY = Math.Max(work.Y, work.Y + work.Height - rect.Height);
        return rect with
        {
            X = Math.Clamp(rect.X, work.X, maxX),
            Y = Math.Clamp(rect.Y, work.Y, maxY)
        };
    }

    /// <summary>按住拖动时，根据指针在窗口内的位移计算新的窗口位置。</summary>
    public static WindowRect Drag(ScreenInfo screen, WindowRect current, double dxDip, double dyDip)
    {
        var scale = screen.Scaling;
        return current with
        {
            X = current.X + (int)(dxDip * scale),
            Y = current.Y + (int)(dyDip * scale)
        };
    }
}
