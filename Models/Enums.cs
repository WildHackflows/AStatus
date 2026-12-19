namespace AStatus.Models;

/// <summary>状态条停靠方式。</summary>
public enum DockMode
{
    /// <summary>贴屏幕顶端，水平居中。</summary>
    Top,

    /// <summary>贴屏幕底部，水平居中。</summary>
    Bottom,

    /// <summary>自由位置，坐标由 <see cref="AppSettings.FreeX"/> / <see cref="AppSettings.FreeY"/> 记录。</summary>
    Free,
}

/// <summary>AStudio 的工作状态。</summary>
public enum StatusKind
{
    Idle,
    Working,
    Waiting,
    Error,
}

/// <summary>主题偏好。</summary>
public enum ThemeMode
{
    Dark,
    Light,
    System,
}

/// <summary>枚举与配置文件字符串之间的映射。集中在此，避免散落在各处的字面量。</summary>
public static class SettingParsing
{
    public static DockMode ParseDock(string? value) => value switch
    {
        "bottom" => DockMode.Bottom,
        "free" => DockMode.Free,
        _ => DockMode.Top
    };

    public static string ToConfig(DockMode dock) => dock switch
    {
        DockMode.Bottom => "bottom",
        DockMode.Free => "free",
        _ => "top"
    };

    public static StatusKind ParseStatus(string? value) => value switch
    {
        "working" => StatusKind.Working,
        "waiting" => StatusKind.Waiting,
        "error" => StatusKind.Error,
        _ => StatusKind.Idle
    };

    public static ThemeMode ParseTheme(string? value) => value switch
    {
        "light" => ThemeMode.Light,
        "system" => ThemeMode.System,
        _ => ThemeMode.Dark
    };

    public static string ToConfig(ThemeMode theme) => theme switch
    {
        ThemeMode.Light => "light",
        ThemeMode.System => "system",
        _ => "dark"
    };
}
