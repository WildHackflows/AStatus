using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System.IO;

namespace AStatus;

public static class DebugSnapshot
{
    /// <summary>将窗口渲染到 PNG，用于无桌面会话下的界面验证。</summary>
    public static void Capture(Window window, string path, int width = 760, int height = 560)
    {
        window.Width = width;
        window.Height = height;
        window.Show();
        window.Position = new PixelPoint(0, 0);

        Dispatcher.UIThread.Post(() =>
        {
            try
            {
                var pixelSize = new PixelSize(width, height);
                var dpi = new Vector(96, 96);
                using var renderTarget = new RenderTargetBitmap(pixelSize, dpi);
                renderTarget.Render(window);
                renderTarget.Save(path);
            }
            catch
            {
                // 渲染失败时静默
            }
        }, DispatcherPriority.Background);
    }
}
