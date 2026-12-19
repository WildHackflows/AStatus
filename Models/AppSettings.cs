using AStatus.Models;

namespace AStatus.Models;

/// <summary>
/// 应用配置。所有持久化字段都是可写的简单类型；合法性校验（Clamp）集中在 <see cref="Normalize"/>，
/// 由加载方在反序列化后调用一次。
/// </summary>
public sealed class AppSettings
{
    public string Theme { get; set; } = "dark";

    /// <summary>top / bottom / free，见 <see cref="DockMode"/>。</summary>
    public string Dock { get; set; } = "top";

    /// <summary>自由模式下状态条左上角的 X 坐标（物理像素），-1 表示未设置。</summary>
    public int FreeX { get; set; } = -1;

    /// <summary>自由模式下状态条左上角的 Y 坐标（物理像素），-1 表示未设置。</summary>
    public int FreeY { get; set; } = -1;

    /// <summary>状态条最大宽度（DIP）。</summary>
    public double Width { get; set; } = 560;

    /// <summary>状态条高度（DIP）。</summary>
    public double Height { get; set; } = 44;

    /// <summary>距屏幕边缘的距离（DIP）。</summary>
    public double EdgeMargin { get; set; } = 10;

    /// <summary>圆角半径。</summary>
    public double CornerRadius { get; set; } = 8;

    /// <summary>背景不透明度 0-1。</summary>
    public double BackgroundOpacity { get; set; } = 0.78;

    /// <summary>鼠标悬停时自动透明并让鼠标穿透。</summary>
    public bool HoverTransparency { get; set; } = true;

    /// <summary>显示时间。</summary>
    public bool ShowTime { get; set; } = true;

    /// <summary>状态点呼吸动画。</summary>
    public bool BreathingDot { get; set; } = true;

    /// <summary>显示状态点。</summary>
    public bool ShowStatusDot { get; set; } = true;

    /// <summary>开机自启动。</summary>
    public bool AutoStart { get; set; } = false;

    /// <summary>状态轮询间隔（毫秒）。</summary>
    public int PollIntervalMs { get; set; } = 1000;

    // ---------------- 派生视图（非持久化） ----------------

    [System.Text.Json.Serialization.JsonIgnore]
    public DockMode DockMode
    {
        get => SettingParsing.ParseDock(Dock);
        set => Dock = SettingParsing.ToConfig(value);
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public ThemeMode ThemeMode
    {
        get => SettingParsing.ParseTheme(Theme);
        set => Theme = SettingParsing.ToConfig(value);
    }

    /// <summary>把所有数值字段收敛到合法区间。加载旧配置或用户手改配置后调用。</summary>
    public void Normalize()
    {
        Width = Math.Clamp(Width, 320, 1200);
        Height = Math.Clamp(Height, 32, 80);
        EdgeMargin = Math.Clamp(EdgeMargin, 0, 60);
        CornerRadius = Math.Clamp(CornerRadius, 0, 28);
        BackgroundOpacity = Math.Clamp(BackgroundOpacity, 0, 1);
        PollIntervalMs = Math.Clamp(PollIntervalMs, 250, 5000);
    }
}
