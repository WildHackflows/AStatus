using System.Text.Json;
using AStatus.Models;

namespace AStatus.Services;

/// <summary>
/// 状态文件的唯一读写入口。
/// 接口：读一条快照（读不到或损坏时返回空闲默认值），写一条快照。
/// </summary>
public static class StatusFile
{
    private static readonly string DirectoryPath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".astatus");

    public static string Path => System.IO.Path.Combine(DirectoryPath, "status.json");
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static readonly StatusSnapshot Idle = new(StatusKind.Idle, "AStudio 空闲", string.Empty);

    private sealed class Dto
    {
        public string? Status { get; set; }
        public string? Message { get; set; }
        public string? UpdatedAt { get; set; }
    }

    /// <summary>读取状态。文件缺失、JSON 损坏或字段非法时返回空闲，不抛异常。</summary>
    public static StatusSnapshot Load()
    {
        try
        {
            if (!File.Exists(Path)) return Idle;
            var dto = JsonSerializer.Deserialize<Dto>(File.ReadAllText(Path), JsonOptions);
            if (dto is null) return Idle;

            var kind = SettingParsing.ParseStatus(dto.Status);
            var message = string.IsNullOrWhiteSpace(dto.Message)
                ? DefaultMessage(kind)
                : dto.Message!;
            var updatedAt = string.IsNullOrWhiteSpace(dto.UpdatedAt)
                ? DateTime.Now.ToString("HH:mm:ss")
                : dto.UpdatedAt!;
            return new StatusSnapshot(kind, message, updatedAt);
        }
        catch
        {
            return Idle;
        }
    }

    /// <summary>写入状态。供调试与测试使用；AStudio 侧通过 set-status 脚本写入。</summary>
    public static void Save(StatusSnapshot snapshot)
    {
        System.IO.Directory.CreateDirectory(DirectoryPath);
        var dto = new Dto
        {
            Status = snapshot.Kind switch
            {
                StatusKind.Working => "working",
                StatusKind.Waiting => "waiting",
                StatusKind.Error => "error",
                _ => "idle"
            },
            Message = snapshot.Message,
            UpdatedAt = snapshot.UpdatedAt
        };
        File.WriteAllText(Path, JsonSerializer.Serialize(dto, JsonOptions));
    }

    public static string DefaultMessage(StatusKind kind) => kind switch
    {
        StatusKind.Working => "AStudio 正在工作",
        StatusKind.Waiting => "等待用户输入",
        StatusKind.Error => "AStudio 出现错误",
        _ => "AStudio 空闲"
    };
}
