using Avalonia.Media;

namespace AStatus.Models;

/// <summary>一次状态快照。从文件读入后已校验：Status 是合法枚举，Message/UpdatedAt 非空。</summary>
public sealed record StatusSnapshot(StatusKind Kind, string Message, string UpdatedAt)
{
    /// <summary>状态对应的主题色。</summary>
    public Color Color => Kind switch
    {
        StatusKind.Working => Color.Parse("#34D399"),
        StatusKind.Waiting => Color.Parse("#FBBF24"),
        StatusKind.Error => Color.Parse("#F87171"),
        _ => Color.Parse("#9AA4B2")
    };

    /// <summary>状态对应的中文标签。</summary>
    public string Label => Kind switch
    {
        StatusKind.Working => "工作中",
        StatusKind.Waiting => "等待中",
        StatusKind.Error => "出错",
        _ => "空闲"
    };
}
